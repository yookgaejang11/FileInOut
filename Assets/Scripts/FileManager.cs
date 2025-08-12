using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FileManager : MonoBehaviour
{
    public InputField textInput;    //txt 저장용 입력
    public InputField nameInput;    //json - 이름
    public InputField stageInput;   //json - stage
    public InputField scoreInput;   //json - 점수
    public Text outputText;         //결과 출력

    #region txt 입력 UI
    public void OnSaveText()
    {
        if(!string.IsNullOrEmpty(textInput.text))
        {
            FileInOut.instance.SaveText(textInput.text);
            outputText.text = "txt 저장 완료";
        }
        else
        {
            outputText.text = "txt 저장 실패";
        }
    }

    public void OnLoadText()
    {
        string result = FileInOut.instance.LoadText();

        if(result != null )
        {
            outputText.text = result;
        }
        else
        {
            outputText.text = "text 파일 로드 실패";
        }
    }

    public void OnAppendText()
    {
        if(!string.IsNullOrEmpty(textInput.text))
        {
            FileInOut.instance.UpdateFile(textInput.text);
            outputText.text = "txt 수정 완료";
        }
        else
        {
            outputText.text = "txt 수정 실패";
        }

    }

    public void OnDeleteText()
    {
        FileInOut.instance.DeleteFile();
        outputText.text = "Txt 삭제 완";
    }
    #endregion

    #region json 입력 UI
    public void OnSaveJson()
    {
        try
        {
            PlayerData player = new PlayerData();
            player.Name = nameInput.text;
            player.Stage = int.Parse(stageInput.text);//숫자만 들어있는 string를 int로 변환
            player.Score = int.Parse(scoreInput.text);

            FileInOut.instance.SaveJson(player);
            outputText.text = "JSON 저장 완료";
        }
        catch(System.Exception e)
        {
            outputText.text = "json 저장 실패 : " + e;
        }
    }

    public void OnLoadJson()
    {
        PlayerData player = FileInOut.instance.Loadjson();
        if( player != null )
        {
            outputText.text = "이름 : " + player.Name + ", 레벨: " + player.Stage + ", 점수: " + player.Score;
        }
        else
        {
            outputText.text = "json 로드 실패";
        }
    }

    public void OnUpdateJson()
    {
        try
        {
            FileInOut.instance.UpdateJsonField(nameInput.text, int.Parse(stageInput.text), int.Parse(scoreInput.text));
            outputText.text = "Json수정 완료";
        }
        catch(System.Exception e)//에러가 뭐가 나왔는지 보도록
        {
            outputText.text = $"Json 수정 실패: {e.Message}";// 이 스트링 안에 인자값처럼 호출 ㄱㄴ
        }
    }

    public void OnDeleteJson()
    {
        FileInOut.instance.DeleteJson();
        outputText.text = "Json 삭제 완료";
    }
    #endregion


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;

[Serializable]
public class PlayerData
{
    public string Name;
    public int Stage;
    public int Score;
}

public class FileInOut : MonoBehaviour
{
    public static FileInOut instance = null;
    /// <summary>
    /// 파일을 저장할 파일 이름
    /// </summary>
    public string textFileName = "textPlayer.txt";
    public string jsonFileName = "jsonPlayer.json";
    /// <summary>
    /// 정보를 저장할 폴더
    /// </summary>
    public string folderName = "PlayerData";
    /// <summary>
    /// 실제 경로들
    /// </summary>
    string folderPath;
    string txtPath;
    string jsonPath;

    private void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        //다양한  플랫폼에서 사용
        Debug.Log(Application.persistentDataPath);
        //현재 어플리케이션의 경로
        Debug.Log(Application.dataPath);
        folderPath = Path.Combine(Application.dataPath, folderName);//경로를 넣으면 순서대로 엮어줌
        txtPath = Path.Combine(Application.dataPath, folderName, textFileName);
        jsonPath = Path.Combine(Application.dataPath, folderName ,jsonFileName);

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    #region txt 파일
    /// <summary>
    /// 폴더가 있는지 확인 후 폴더를 생성
    /// </summary>
    public void CreateFolder()
    {
        if(!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            Debug.Log("폴더 생성 완료");
        }
    }

    /// <summary>
    /// 텍스트 파일 저장
    /// </summary>
    /// <param name="content"></param>
    public void SaveText(string content)
    {
        CreateFolder();
        File.WriteAllText(txtPath, content);

        Debug.Log("txt파일 저장 완료");

        
    }

    public string LoadText()
    {
        if(File.Exists(txtPath))
        {
            return File.ReadAllText(txtPath);
        }
        Debug.Log("txt 파일 로드 실패");
        return null;
    }

    public void UpdateFile(string newContent)
    {
        if(File.Exists(txtPath))
        {
            File.WriteAllText(txtPath , newContent);
            Debug.Log("txt 파일 수정 완료");
        }
        else
        {
            Debug.LogWarning("txt 파일 수정 실패");//에러 떴을때 멈추고 싶으면 LogError warning는 눈에 띄게
        }
    }

    public void DeleteFile()
    {
        if (File.Exists(txtPath))
        {
            File.Delete(txtPath);
            Debug.Log("txt 파일 삭제 완료");
        }
        else
        {
            Debug.LogWarning("txt 파일 삭제 실패");
        }
    }
    #endregion


    #region json 파일
    public void SaveJson(PlayerData player)
    {
        //prettyPrint란 json 형태의 모양을 사람이 읽기 쉽게 표기해주는 방식(false면 한줄로 쭉 나오고, true면 단락 나눠서 나옴)
        string jsonString = JsonUtility.ToJson(player, true);
        File.WriteAllText(jsonPath, jsonString);
        Debug.Log("JSON 저장 완");
    }

    public PlayerData Loadjson()
    {
        if(File.Exists(jsonPath))
        {
            string json = File.ReadAllText(jsonPath);
            return JsonUtility.FromJson<PlayerData>(json);
        }
        else
        {
            Debug.LogWarning("Json 파일 로드 실패");
            return null;
        }
    }

    public void UpdateJsonField(string name, int stage, int score)
    {
        PlayerData data = Loadjson();
        if(data != null)
        {
            data.Name = name;
            data.Stage = stage;
            data.Score = score;
            SaveJson(data);
            Debug.Log("json 파일 저장 완료");
        }

    }

    public void DeleteJson()//window에서는 상관없지만 다른 플랫폼에서 파일 입츌력이 안된다면 readwrite 권한 ㄱㄴ한지 확인해야함
    {
        if (File.Exists(txtPath))
        {
            File.Delete(jsonPath);
            Debug.Log("json 파일 삭제 완료");
        }
    }

    #endregion
}

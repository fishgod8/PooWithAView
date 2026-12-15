using System.Security.Cryptography;
using UnityEngine;

public class Difficulty : MonoBehaviour
{
    public enum Option {Easy, Medium, Hard}
	public Option currDifficulty {get; set;} = Option.Hard;
	private void Awake()
	{
		DontDestroyOnLoad(gameObject);
	}
	public void OnClick(int opt)
	{
		switch (opt)
		{
			case 0:
				currDifficulty = Option.Easy;
				break;
			case 1:
				currDifficulty = Option.Medium;
				break;
			case 2:
				currDifficulty = Option.Hard;
				break;
		}
	}
}

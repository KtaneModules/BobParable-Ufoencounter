using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using KModkit;

public class UfoBobParableScript : MonoBehaviour {

	//Setup
	public KMAudio Audio;
	public KMBombInfo bomb;
	public KMBombModule module;

	public KMSelectable[] buttons;
	public AudioClip[] sounds;

	//Variables Used Throughout
	private int stage = 1;
	public int soundIndex = 0;
	public string soundName = "Sound";
	private string colorAnswer = "Red";
	private bool firstTime = true;
	private bool soundActive = false;

	static int moduleIdCounter = 1;
	int moduleId;

	private bool moduleSolved = false;
	private bool incorrect;


	void Awake() {
		moduleId = moduleIdCounter++;
		foreach (KMSelectable button in buttons) {
			KMSelectable pressedButton = button;
			button.OnInteract += delegate () { buttonPress(pressedButton); return false; };
		}
	}

	// Use this for initialization
	void Start() {
		incorrect = false;
		stage = 1;
		GetComponent<KMSelectable>().OnFocus += delegate
        {
			if (firstTime){
				firstTime = false;
				soundIndex = UnityEngine.Random.Range(0,2);
				StartCoroutine(playSound(sounds[soundIndex]));
				PickColor();
			}
        };
	}

	IEnumerator playSound(AudioClip sound){
		soundActive = true;
		Audio.PlaySoundAtTransform(sound.name, transform);
		yield return new WaitForSeconds(sound.length);
		soundActive = false;
	}

	void PickColor(){
		if (stage > 5){
			GetComponent<KMBombModule>().HandlePass();
			Audio.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.CorrectChime, transform);
			moduleSolved = true;
			return;
		}
		Debug.Log("[Bob's Parable #" + moduleId + "] Stage " + stage);
		if(stage > 1){
			soundIndex = UnityEngine.Random.Range(0,56);
			soundName = sounds[soundIndex].name;
			StartCoroutine(playSound(sounds[soundIndex]));
		}
		if(soundIndex % 2 == 0){
			colorAnswer = "Blue";
			Debug.Log("[Bob's Parable #" + moduleId + "] Your reference color is " + "Blue!");
		}
		else{
			colorAnswer = "Red";
			Debug.Log("[Bob's Parable #" + moduleId + "] Your reference color is " + "Red!");
		}
	}

	void buttonPress(KMSelectable button){
		if(moduleSolved || soundActive){
			return;
		}
		if(button.GetComponentInChildren<TextMesh>().text == "▸"){
			StartCoroutine(playSound(sounds[soundIndex]));
			return;
		}
		Debug.Log("[Bob's Parable #" + moduleId + "] The button you pressed is " + button.GetComponentInChildren<TextMesh>().text);
		//Stage 1 - ALWAYS Opposite
		if(stage == 1){
			if(button.GetComponentInChildren<TextMesh>().text != colorAnswer){
				stage ++;
				PickColor();
			}
			else{
				incorrect = true;
			}
		}
		//Stage 2 - Look at Table, and do opposite than what table says.
		else if(stage == 2){
			if (soundIndex > 27){
				if(button.GetComponentInChildren<TextMesh>().text == colorAnswer){
				stage ++;
				PickColor();
				}
				else{
				incorrect = true;
				}
			}
			else{
				if(button.GetComponentInChildren<TextMesh>().text != colorAnswer){
				stage ++;
				PickColor();
				}
				else{
				incorrect = true;
				}
			}
		}
		//Stage 3+ - Look at table, and decide to obey or disobey as needed. If obey, solve module.
		else{
			if (soundIndex < 28){
				if(button.GetComponentInChildren<TextMesh>().text == colorAnswer){
				GetComponent<KMBombModule>().HandlePass();
				Audio.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.CorrectChime, transform);
				moduleSolved = true;
				}
				else{
				incorrect = true;
				}
			}
			else{
				if(button.GetComponentInChildren<TextMesh>().text != colorAnswer){
				stage ++;
				PickColor();
				}
				else{
				incorrect = true;
				}
			}
		}
		if(incorrect){
			GetComponent<KMBombModule>().HandleStrike();
			Debug.Log("[Bob's Parable #" + moduleId + "] You pressed the wrong button! Resetting...");
			incorrect = false;
			stage = 1;
			soundIndex = UnityEngine.Random.Range(0,2);
			StartCoroutine(playSound(sounds[soundIndex]));
			PickColor();
		}

		button.AddInteractionPunch();
		Audio.PlayGameSoundAtTransform(KMSoundOverride.SoundEffect.BigButtonPress, transform);
	}
	
}

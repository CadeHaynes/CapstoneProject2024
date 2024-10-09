using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Playables;
using FMODUnity;

public class ComicPage : MonoBehaviour
{
	private enum ComicState
	{
		Playing,
		PlayingWithPrompt,
		Finished,
		FinishedWithPrompt
	}

	[SerializeField] private Image _buttonPrompt;
	//[SerializeField] private Animator animator;
	[SerializeField] private PlayableDirector _director;
	[SerializeField] private GameObject _camera;
	[SerializeField] private Vector3 _cameraEndPosition;
	[SerializeField] private float _cameraEndSize;
	[SerializeField] private float BUTTON_PROMPT_TIMER;
	[SerializeField] private string _startSceneName;
	private float _timerFinishTime = -1.0f;
	private ComicState _state = ComicState.Playing;
	
	private bool animationFinished()
	{
		//return animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1.0f;
		return _director.time >= _director.duration;
	}

	private bool pressedButton()
	{
		Gamepad gamepad = Gamepad.current;
		if (gamepad != null)
			return gamepad.buttonSouth.wasPressedThisFrame;

		return false;
	}

	private void startTimer()
	{
		_timerFinishTime = Time.time + BUTTON_PROMPT_TIMER;
	}
	
	private bool timerFinished()
	{
		return _timerFinishTime > 0.0f && Time.time >= _timerFinishTime;
	}

	private void skipAnimation()
	{
		_director.time = _director.duration;
	}

	private void startGame()
	{
		//RuntimeManager.MuteAllEvents(true);
		SceneManager.LoadScene(_startSceneName);
	}

	private void moveToState(ComicState newState)
	{
		switch (newState)
		{
			case ComicState.PlayingWithPrompt:
				_buttonPrompt.enabled = true;
				break;
			case ComicState.Finished:
				if (!animationFinished())
					skipAnimation();
				startTimer();
				break;
			case ComicState.FinishedWithPrompt:
				if (!animationFinished())
					skipAnimation();
				_buttonPrompt.enabled = true;
				break;
			default:
				Debug.LogError("Unknown ComicState in ComicPage class!");
				break;
		}

		_state = newState;
	}
	
	public void Update()
	{
		switch (_state)
		{
			case ComicState.Playing:
				if (pressedButton())
					moveToState(ComicState.PlayingWithPrompt);
				if (animationFinished())
					moveToState(ComicState.Finished);
				break;
			case ComicState.PlayingWithPrompt:
				if (pressedButton())
					moveToState(ComicState.FinishedWithPrompt);
				if (animationFinished())
					moveToState(ComicState.FinishedWithPrompt);
				break;
			case ComicState.Finished:
				if (pressedButton())
					moveToState(ComicState.FinishedWithPrompt);
				if (timerFinished())
					moveToState(ComicState.FinishedWithPrompt);
				break;
			case ComicState.FinishedWithPrompt:
				if (pressedButton())
					startGame();
				break;
			default:
				Debug.LogError("Unknown ComicState in ComicPage class!");
				break;
		}
	}
}
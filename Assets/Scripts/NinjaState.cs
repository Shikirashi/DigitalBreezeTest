using UnityEngine;
public enum PlayerState {
	Idle,       //0
	Moving,     //1
	Jumping,    //2
	Attacking,  //3
	Hurt,       //4
	Dead        //5
}
public class NinjaState : MonoBehaviour {
	public Animator animator;
	public PlayerState currentState;
	void Start() {
		animator = GetComponent<Animator>();
	}

	public void ChangeState(PlayerState newState) {
		currentState = newState;
		if (animator != null) animator.SetInteger("state", (int)newState);
	}
}

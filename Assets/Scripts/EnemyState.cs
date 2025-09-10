using UnityEngine;
public enum OpponentState {
	Idle,       //0
	Move,       //1
	Jumping,    //2
	Attacking,  //3
	Hurt,       //4
	Dead,       //5

}
public class EnemyState : MonoBehaviour {
	public Animator animator;
	public OpponentState currentState;
	void Start() {
		animator = GetComponent<Animator>();
	}

	public void ChangeState(OpponentState newState) {
		currentState = newState;
		if (animator != null) animator.SetInteger("state", (int)newState);
	}
}

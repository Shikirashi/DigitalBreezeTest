using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


[RequireComponent(typeof(Rigidbody2D))]
public class NinjaController : MonoBehaviour {
	public float moveSpeed = 5f;
	public float jumpForce = 7f;

	private Rigidbody2D rb;
	private Vector2 moveInput;
	[SerializeField] private bool isGrounded = false;
	[SerializeField] private bool isJumping = false;
	[SerializeField] private bool isMoving = false;
	[SerializeField] private bool jumpPressed = false;
	[SerializeField] private bool attackPressed = false;
	[SerializeField] float characterScale;
	[SerializeField] private bool canMove = true;

	[SerializeField] SpriteRenderer damageHitbox;
	public LayerMask enemyLayer;

	public Transform groundCheck;
	public float groundRadius = 0.2f;
	public LayerMask groundLayer;

	private bool takingDamage, attacking;
	private bool dead;
	private NinjaState state;
	public float health, maxHealth, damage;
	public Image healthBar;

	private void Awake() {
		rb = GetComponent<Rigidbody2D>();
		characterScale = transform.localScale.x;
		state = GetComponent<NinjaState>();
		health = maxHealth;
		healthBar.fillAmount = health / maxHealth;
	}

	private void Update() {
		if (Input.GetKeyDown(KeyCode.H)) {
			TakeDamage(1f);
		}
		if (Input.GetKeyDown(KeyCode.T)) {
			Die();
		}
		if (Input.GetKeyDown(KeyCode.R)) {
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}

		if (jumpPressed)
			state.ChangeState(PlayerState.Jumping);

		if (attackPressed && !attacking)
			state.ChangeState(PlayerState.Attacking);

		if (takingDamage)
			state.ChangeState(PlayerState.Hurt);

		if (dead)
			state.ChangeState(PlayerState.Dead);


		switch (state.currentState) {
			case PlayerState.Idle:
				HandleIdle();
				break;

			case PlayerState.Moving:
				HandleMoving();
				break;

			case PlayerState.Jumping:
				HandleJumping();
				break;

			case PlayerState.Attacking:
				HandleAttacking();
				break;

			case PlayerState.Hurt:
				HandleDamage();
				break;

			case PlayerState.Dead:
				HandleDeath();
				break;
		}
	}

	private void HandleDeath() {
		//player is dead
		Debug.Log("Player dead");
		if (dead) {
			canMove = false;
			state.animator.SetTrigger("dead");
			dead = false;
		}
	}

	private void HandleDamage() {
		//reduce health
		//Debug.Log("Player takes damage");
		canMove = false;
	}

	private void HandleAttacking() {
		canMove = false;
		if (!attacking) {
			attacking = true;
			Bounds b = damageHitbox.bounds;
			Vector2 center = b.center;
			Vector2 size = b.size; Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f, enemyLayer);

			foreach (Collider2D hit in hits) {
				if (hit.transform.root.gameObject != gameObject) {
					EnemyController enemy = hit.GetComponent<EnemyController>();
					if (enemy != null && enemy.health > 0f) {
						enemy.TakeDamage(damage);
						break;
					}
				}
			}
		}
	}

	private void HandleJumping() {
		if (isJumping) {
			if (isGrounded && !isMoving) {
				state.ChangeState(PlayerState.Idle);
			}
			else if (isGrounded && isMoving) {
				state.ChangeState(PlayerState.Moving);
			}
		}
	}

	private void HandleIdle() {
		if (Mathf.Abs(moveInput.x) > 0.01f)
			state.ChangeState(PlayerState.Moving);
	}

	private void HandleMoving() {
		if (Mathf.Abs(moveInput.x) < 0.01f)
			state.ChangeState(PlayerState.Idle);
	}


	private void FixedUpdate() {
		isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);

		if (canMove) {
			rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
		}
		else {
			rb.linearVelocity = new Vector2(0f, 0f);
		}
		isMoving = rb.linearVelocityX != 0f;
		isJumping = (rb.linearVelocityY != 0f);
	}

	public void OnMove(InputAction.CallbackContext context) {
		moveInput = context.ReadValue<Vector2>();
		if (health > 0f) {
			if (moveInput.x > 0.01f)
				transform.localScale = new Vector3(characterScale, characterScale, characterScale);   // facing right
			else if (moveInput.x < -0.01f)
				transform.localScale = new Vector3(-characterScale, characterScale, characterScale);  // facing left
		}
	}

	public void OnJump(InputAction.CallbackContext context) {
		if (context.performed && isGrounded && canMove) {
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
			jumpPressed = true;
		}
		else if (context.canceled) {
			jumpPressed = false;
		}
	}

	public void OnAttack(InputAction.CallbackContext context) {
		if (isGrounded) {
			if (context.performed) {
				attackPressed = true;
			}
			else if (context.canceled) {
				attackPressed = false;
			}
		}
	}

	public void TakeDamage(float damage) {
		takingDamage = true;
		health -= damage;
		Mathf.Clamp(health, 0, maxHealth);
		healthBar.fillAmount = health / maxHealth;
		if (health <= 0f) {
			Die();
		}
	}
	public void Die() {
		dead = true;
	}

	public void EndDamage() {
		takingDamage = false;
		attacking = false;
		print("Ending damage");
		if (moveInput != Vector2.zero) {
			state.ChangeState(PlayerState.Moving);
		}
		else {
			state.ChangeState(PlayerState.Idle);
		}
		canMove = true;
	}

	public void EndAttack() {
		Debug.LogWarning("Ending player attack");
		if (moveInput != Vector2.zero) {
			state.ChangeState(PlayerState.Moving);
		}
		else {
			state.ChangeState(PlayerState.Idle);
		}
		canMove = true;
		attacking = false;
	}
	private void OnDrawGizmos() {
		if (groundCheck != null) {
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
		}
		if (damageHitbox != null) {
			Bounds b = damageHitbox.GetComponent<BoxCollider2D>().bounds;
			Gizmos.DrawWireCube(b.center, b.size);
		}
	}
}

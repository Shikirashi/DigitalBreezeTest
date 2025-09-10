using UnityEngine;
using UnityEngine.UI;

public class EnemyController : MonoBehaviour {
	public Transform player;
	private Rigidbody2D rb;
	float enemyScale;
	private EnemyState state;

	public float moveSpeed = 2f;
	public float wanderRange = 5f;
	[SerializeField] private Vector2 moveTarget;
	public Transform groundCheck;
	public float groundRadius = 0.2f;
	public LayerMask groundLayer;
	private bool isGrounded;

	public float chaseRange = 5f;
	public float attackRange = 1.5f;
	[SerializeField] SpriteRenderer damageHitbox;

	[SerializeField] private bool canMove = true, attacking;
	public float health, maxHealth, damage;
	public Image healthBar;
	private bool dead;
	[SerializeField] LayerMask playerLayer;

	private void Awake() {
		rb = GetComponent<Rigidbody2D>();
		enemyScale = transform.localScale.y;
		state = GetComponent<EnemyState>();
		state.currentState = OpponentState.Idle;
		health = maxHealth;
		healthBar.fillAmount = health / maxHealth;
	}

	private void Update() {
		isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
		switch (state.currentState) {
			case OpponentState.Idle:
				if (Random.value < 0.01f && isGrounded) {
					state.ChangeState(OpponentState.Move);
					PickNewWanderTarget();
				}

				if (Vector2.Distance(transform.position, player.position) < chaseRange) {
					moveTarget = player.position;
					state.ChangeState(OpponentState.Move);
				}
				break;

			case OpponentState.Move:
				MoveTowards(moveTarget);

				if ((Mathf.Abs(transform.position.x - moveTarget.x)) < 0.2f) {
					state.ChangeState(OpponentState.Idle);
				}

				if (Vector2.Distance(transform.position, player.position) < attackRange && !attacking) {
					state.ChangeState(OpponentState.Attacking);
				}

				break;

			case OpponentState.Attacking:
				rb.linearVelocity = Vector2.zero;

				if (!attacking) {
					attacking = true;
					canMove = false;
					Debug.Log("Enemy attacks player!");
					Bounds b = damageHitbox.bounds;
					Vector2 center = b.center;
					Vector2 size = b.size;
					Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, 0f, playerLayer);

					foreach (Collider2D hit in hits) {
						if (hit.transform.root.gameObject != gameObject) {
							NinjaController ninja = hit.GetComponent<NinjaController>();
							if (ninja != null && ninja.health > 0f) {
								print("Damaging player");
								ninja.TakeDamage(damage);
								break;
							}
						}
					}
				}

				if (Vector2.Distance(transform.position, player.position) > attackRange) {
					EndAttack();
				}
				break;

			case OpponentState.Hurt:
				break;

			case OpponentState.Dead:
				break;
		}
	}

	private void MoveTowards(Vector2 target) {
		if (health > 0f) {
			if (canMove) {
				float directionX = Mathf.Sign(target.x - transform.position.x);
				rb.linearVelocity = new Vector2(directionX * moveSpeed, rb.linearVelocityY);
			}

			if (rb.linearVelocityX > 0.1f)
				transform.localScale = new Vector3(enemyScale, enemyScale, enemyScale);   // facing right
			else if (rb.linearVelocityX < -0.1f)
				transform.localScale = new Vector3(-enemyScale, enemyScale, enemyScale);  // facing left
		}

	}

	private void PickNewWanderTarget() {
		attacking = false;
		float randomX = Random.Range(-wanderRange, wanderRange);
		Mathf.Clamp(randomX, -9f, 9f);
		moveTarget = new Vector2(randomX, transform.position.y);
	}

	public void TakeDamage(float damage) {
		Debug.Log("Enemy took " + damage + " damage!");
		state.ChangeState(OpponentState.Hurt);

		health -= damage;
		Mathf.Clamp(health, 0, maxHealth);
		healthBar.fillAmount = health / maxHealth;
		if (health <= 0f) {
			dead = true;
			canMove = false;
			Die();
		}
	}

	private void Die() {
		state.ChangeState(OpponentState.Dead);
		print("Enemy dead");
		if (dead) {
			canMove = false;
			state.animator.SetTrigger("dead");
			dead = false;
		}
	}


	public void EndDamage() {
		print("Ending damage");
		canMove = true;
		attacking = false;
		state.ChangeState(OpponentState.Idle);
	}
	public void EndAttack() {
		Debug.LogWarning("Ending enemy attack");
		attacking = false;
		canMove = true;
		state.ChangeState(OpponentState.Idle);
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

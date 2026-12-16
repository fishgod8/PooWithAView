using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;
using UnityEngine.Rendering;

public class PatrollerEnemy : MonoBehaviour
{
	private enum State {Patrol, Chase}
	private State currState = State.Patrol;
	private enum Animal {Cow, Sheep, Pig}
	[SerializeField] private Animal currAnimal = Animal.Cow;
	// cow specs
	[SerializeField] private float cowMoveSpeed = 1f;
	[SerializeField] private float cowChaseSpeed = 2f;
	[SerializeField] private float cowLaunchBack = -20f;
	[SerializeField] private float cowLaunchHeight = 6f;
	private float cowLaunchPoopIncrease = 0.05f;
	[SerializeField] private AudioSource cowSource;
	[SerializeField] private AudioClip cowClip;
	// sheep specs
	private float sheepMoveSpeed = 2f;
	private float sheepChaseSpeed = 3f;
	private float sheepLaunchBack = -15f;
	private float sheepLaunchHeight = 5f;
	private float sheepLaunchPoopIncrease = 0.025f;
	[SerializeField] private AudioSource sheepSource;
	[SerializeField] private AudioClip sheepClip;
	// pig specs
	private float pigMoveSpeed = 3f;
	private float pigChaseSpeed = 4f;
	private float pigLaunchBack = -10f;
	private float pigLaunchHeight = 4f;
	private float pigLaunchPoopIncrease = 0.01f;
	[SerializeField] private AudioSource pigSource;
	[SerializeField] private AudioClip pigClip;
	[SerializeField] private SoundEffectScript se;
	private Transform player;
    [SerializeField] private float patrolDistance = 5f;
	[SerializeField] private float chaseDistance = 6f;
	[SerializeField] private float loseDistance = 8f;
	private float flickerBuffer = 1f;
	private Vector2 startPosition;
	public float moveSpeed = 2f;
	public float chaseSpeed = 4f;
    private bool movingRight = true;
    public Transform groundCheck;
    public float detectionDistance = 0.5f;
    public LayerMask groundLayer;
    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
		startPosition = transform.position;
		GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }
	private void Update()
	{
		if (player == null) return;
		float playerDistance = Vector2.Distance(transform.position, player.position);
		if (currState == State.Patrol && playerDistance <= chaseDistance)
		{
			currState = State.Chase;
		} else if (currState == State.Chase && playerDistance > loseDistance)
		{
			currState = State.Patrol;
			startPosition = transform.position;
		}
	}

	private void FixedUpdate()
    {
		if (currState == State.Patrol)
		{
			Patrol();
		} else if (currState == State.Chase)
		{
			Chase();
		}
	}
	private void Patrol()
	{
		float direction = movingRight ? 1f : -1f;
		float currMoveSpeed = moveSpeed;
		switch (currAnimal)
		{
			case Animal.Cow:
				currMoveSpeed = cowMoveSpeed;
				break;
			case Animal.Sheep:
				currMoveSpeed = sheepMoveSpeed;
				break;
			case Animal.Pig:
				currMoveSpeed = pigMoveSpeed;
				break;
		}
		rb.linearVelocity = new Vector2(direction * currMoveSpeed, rb.linearVelocity.y);
        
		float distanceFromStart = transform.position.x - startPosition.x;
        // Flip if there is no ground ahead or if hitting a wall
        if (CliffOrWall() || (movingRight && distanceFromStart >= patrolDistance) || (!movingRight && distanceFromStart <= -patrolDistance))
        {
            Flip();
        }
	}
	private void Chase()
	{
		if ((movingRight && player.position.x < transform.position.x - flickerBuffer) || (!movingRight && player.position.x > transform.position.x + flickerBuffer))
		{
			Flip();
		}
		float direction = movingRight ? 1f : -1f;
		if (CliffOrWall())
		{
			rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
			return;
		}
		float currChaseSpeed = chaseSpeed;
		switch (currAnimal)
		{
			case Animal.Cow:
				currChaseSpeed = cowChaseSpeed;
				break;
			case Animal.Sheep:
				currChaseSpeed = sheepChaseSpeed;
				break;
			case Animal.Pig:
				currChaseSpeed = pigChaseSpeed;
				break;
		}
		rb.linearVelocity = new Vector2(direction * currChaseSpeed, rb.linearVelocity.y);

	}
	private bool CliffOrWall()
	{
		float direction = movingRight ? 1f : -1f;
		RaycastHit2D groundInfo = Physics2D.Raycast(groundCheck.position, Vector2.down, detectionDistance, groundLayer);
        RaycastHit2D wallInfo = Physics2D.Raycast(groundCheck.position, Vector2.right * direction, detectionDistance, groundLayer);
		return !groundInfo.collider || wallInfo.collider;
	}
    private void Flip()
    {
        movingRight = !movingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }
	private void OnCollisionEnter2D(Collision2D collision)
	{
		GameObject other = collision.gameObject;
		if (other.TryGetComponent<PlayerMovement>(out PlayerMovement pm))
		{
			switch (currAnimal)
			{
				case Animal.Cow:
					pm.LaunchBackwards(cowLaunchBack, cowLaunchHeight, cowLaunchPoopIncrease);
					se.PlaySound(cowSource, cowClip);
					break;
				case Animal.Sheep:
					pm.LaunchBackwards(sheepLaunchBack, sheepLaunchHeight, sheepLaunchPoopIncrease);
					se.PlaySound(sheepSource, sheepClip);
					break;
				case Animal.Pig:
					pm.LaunchBackwards(pigLaunchBack, pigLaunchHeight, pigLaunchPoopIncrease);
					se.PlaySound(pigSource, pigClip);
					break;
			}
			
		}
	}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooting : MonoBehaviour
{
	public Transform firePoint;
	public GameObject bulletPrefab;
	public float bulletForce = 20f;
	public float fireRate = 0.25f; // shots per second
	public int damage = 1;
	public int multiShotCount = 1;

	private float lastFireTime = 0f;

	void Update()
	{
		if (Input.GetButton("Fire1") && Time.time - lastFireTime >= fireRate)
		{
			Shoot();
			lastFireTime = Time.time;
		}
	}

	void Shoot()
	{
		float angleStep = 10f; // degrees between bullets for multi-shot
		float startAngle = -(multiShotCount - 1) * angleStep / 2f;
		for (int i = 0; i < multiShotCount; i++)
		{
			float angle = startAngle + i * angleStep;
			Quaternion rot = firePoint.rotation * Quaternion.Euler(0, 0, angle);
			GameObject bullet = Instantiate(bulletPrefab, firePoint.position, rot);
			Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
			rb.AddForce(rot * Vector3.up * bulletForce, ForceMode2D.Impulse);
			// If your bullet has a damage script, set its damage here
			var bulletDamage = bullet.GetComponent<Projectile>();
			if (bulletDamage != null)
				bulletDamage.damage = damage;
		}
		AudioManager.Instance?.PlayShoot();
	}
}

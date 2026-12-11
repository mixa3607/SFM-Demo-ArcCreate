using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Judgement;
using ArcCreate.Utility.Extension;
using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace ArcCreate.Gameplay.Particle
{
	/// <summary>Gameplay particle manager that pools arc/hold particles and drives judgement text, tap, and early/late offset displays, registered as Services.Particle.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 1)]
	public class ParticleService : MonoBehaviour, IParticleService
	{
		[SerializeField]
		private Camera gameplayCamera;
	
		[Header("Text particle")]
		[SerializeField]
		private GameObject textParticlePrefab;
	
		[SerializeField]
		private Material perfectMaterial;
	
		[SerializeField]
		private Material goodMaterial;
	
		[SerializeField]
		private Material missMaterial;
	
		[SerializeField]
		[Header("Early late display")]
		private TMP_Text earlyLateText;
	
		[SerializeField]
		private RectTransform earlyLateTransform;
	
		[SerializeField]
		private Color earlyColor;
	
		[SerializeField]
		private Color lateColor;
	
		[Header("Other particles")]
		[SerializeField]
		private GameObject tapParticlePrefab;
	
		[SerializeField]
		private GameObject tapSfxParticlePrefab;
	
		[SerializeField]
		private GameObject arcNoteParticlePrefab;
	
		[SerializeField]
		private GameObject classicArcNoteParticlePrefab;
	
		[SerializeField]
		private GameObject holdNoteParticlePrefab;
	
		[Header("Parents")]
		[SerializeField]
		private Transform tapParticleParent;
	
		[SerializeField]
		private Transform textParticleParent;
	
		[SerializeField]
		private Transform longNoteParticleParent;
	
		[SerializeField]
		private RectTransform screenParticlesRect;
	
		[SerializeField]
		[Header("Numbers")]
		private int arcParticlePoolCount = 4;
	
		[SerializeField]
		private int holdParticlePoolCount = 6;
	
		/// <summary>Duration in seconds of the early/late text slide-and-fade animation after each early or late judgement.</summary>
		[SerializeField]
		private float earlyLateLength = 0.5f;
	
		[SerializeField]
		private float earlyLateFromY;
	
		[SerializeField]
		private float earlyLateToY;
	
		/// <summary>Seconds an arc or hold particle keeps playing after its last emitted position before being returned to its pool.</summary>
		[SerializeField]
		private float longParticlePersistDuration;
	
		private ExternalTexture perfectMaterialTexture;
	
		private ExternalTexture goodMaterialTexture;
	
		private ExternalTexture missMaterialTexture;
	
		private ExternalTexture arcParticleTexture;
	
		private ExternalTexture holdParticleTexture;
	
		private Particle tapParticle;
	
		private Particle tapSfxParticle;
	
		private Particle perfectTextParticle;
	
		private Particle goodTextParticle;
	
		private Particle missTextParticle;
	
		private Pool<Particle> arcParticlePool;
	
		private Pool<Particle> classicArcParticlePool;
	
		private Pool<Particle> holdParticlePool;
	
		private float lastEarlyLateRealTime = float.MinValue;
	
		private readonly char[] offsetCharArray;
	
		private readonly Dictionary<LongNote, ParticleSchedule> playingArcParticles;
	
		private readonly Dictionary<int, ParticleSchedule> playingClassicArcParticles;
	
		private readonly Dictionary<LongNote, ParticleSchedule> playingHoldParticles;
	
		private readonly List<LongNote> arcParticlesToPrune;
	
		private readonly List<int> classicArcParticlesToPrune;
	
		private readonly List<LongNote> holdParticlesToPrune;
	
		private Material PerfectMaterial { get; set; }
	
		private Material GoodMaterial { get; set; }
	
		private Material MissMaterial { get; set; }
	
		public void UpdateParticles()
		{
			float time = Time.time;
			if (time <= lastEarlyLateRealTime + earlyLateLength)
			{
				float progress = (time - lastEarlyLateRealTime) / earlyLateLength;
				float inverse = 1f - progress;
				float fade = 1f - inverse * inverse * inverse;
				float y = (earlyLateToY - earlyLateFromY) * fade + earlyLateFromY;
				earlyLateTransform.anchoredPosition = new Vector2(0f, y);
				Color color = earlyLateText.color;
				color.a = 1f - fade;
				earlyLateText.color = color;
			}
	
			arcParticlesToPrune.Clear();
			foreach (KeyValuePair<LongNote, ParticleSchedule> pair in playingArcParticles)
			{
				if (time >= pair.Value.ExpireAt)
				{
					pair.Value.Particle.Stop();
					arcParticlePool.Return(pair.Value.Particle);
					arcParticlesToPrune.Add(pair.Key);
				}
			}
			foreach (LongNote key in arcParticlesToPrune)
			{
				playingArcParticles.Remove(key);
			}
	
			classicArcParticlesToPrune.Clear();
			foreach (KeyValuePair<int, ParticleSchedule> classicArcPair in playingClassicArcParticles)
			{
				if (time >= classicArcPair.Value.ExpireAt)
				{
					classicArcPair.Value.Particle.Stop();
					classicArcParticlePool.Return(classicArcPair.Value.Particle);
					classicArcParticlesToPrune.Add(classicArcPair.Key);
				}
			}
			foreach (int colorId in classicArcParticlesToPrune)
			{
				playingClassicArcParticles.Remove(colorId);
			}
	
			holdParticlesToPrune.Clear();
			foreach (KeyValuePair<LongNote, ParticleSchedule> holdPair in playingHoldParticles)
			{
				if (time >= holdPair.Value.ExpireAt)
				{
					holdPair.Value.Particle.Stop();
					holdParticlePool.Return(holdPair.Value.Particle);
					holdParticlesToPrune.Add(holdPair.Key);
				}
			}
			foreach (LongNote holdReference in holdParticlesToPrune)
			{
				playingHoldParticles.Remove(holdReference);
			}
		}
	
		public void PlayTapParticle(Vector3 worldPosition, JudgementResult result, bool isSFX)
		{
			if (result.IsMiss())
			{
				return;
			}
			Particle particle = isSFX ? tapSfxParticle : tapParticle;
			Vector3 viewportPosition = gameplayCamera.WorldToViewportPoint(worldPosition);
			viewportPosition.z = 100f;
			particle.Emit(gameplayCamera.ViewportToWorldPoint(viewportPosition));
		}
	
		public void PlayTextParticle(Vector3 worldPosition, JudgementResult result, Option<int> offset)
		{
			if (!Settings.ShowMaxJudgement.Value && result.IsMax())
			{
				return;
			}
			if (!Settings.ShowPerfectJudgement.Value && result.IsPerfect() && !result.IsMax())
			{
				return;
			}
			if (!Settings.ShowGoodJudgement.Value && result.IsGood())
			{
				return;
			}
			if (!Settings.ShowMissJudgement.Value && result.IsMiss())
			{
				return;
			}
	
			Particle particle;
			if (result.IsPerfect())
			{
				particle = perfectTextParticle;
			}
			else if (result.IsGood())
			{
				particle = goodTextParticle;
			}
			else
			{
				particle = missTextParticle;
			}
	
			Vector3 viewportPosition = gameplayCamera.WorldToViewportPoint(worldPosition);
			viewportPosition.z = 100f;
			particle.Emit(gameplayCamera.ViewportToWorldPoint(viewportPosition));
	
			if (result.IsEarly() && (result.IsGood() || Settings.ShowEarlyLatePerfect.Value))
			{
				ShowEarlyLate(offset, "EARLY");
				earlyLateText.color = earlyColor;
				lastEarlyLateRealTime = Time.time;
				return;
			}
	
			if (!result.IsLate() || (!result.IsGood() && !Settings.ShowEarlyLatePerfect.Value))
			{
				return;
			}
	
			ShowEarlyLate(offset, "LATE");
			earlyLateText.color = lateColor;
			lastEarlyLateRealTime = Time.time;
		}
	
		private void ShowEarlyLate(Option<int> offset, string fallbackText)
		{
			if (Settings.DisplayMsDifference.Value && offset.HasValue)
			{
				SetOffsetNumber(offsetCharArray, offset.Value, out int length);
				earlyLateText.SetCharArray(offsetCharArray, offsetCharArray.Length - length, length);
			}
			else
			{
				earlyLateText.SetText(fallbackText);
			}
		}
	
		public void PlayHoldParticle(LongNote reference, Vector3 worldPosition)
		{
			float time = Time.time;
			Vector2 screenPosition = ConvertToScreen(worldPosition);
			if (playingHoldParticles.ContainsKey(reference))
			{
				ParticleSchedule schedule = playingHoldParticles[reference];
				schedule.Particle.transform.localPosition = new Vector3(screenPosition.x, screenPosition.y, 0f);
				schedule.ExpireAt = time + longParticlePersistDuration;
				playingHoldParticles[reference] = schedule;
			}
			else
			{
				Particle particle = holdParticlePool.Get();
				particle.transform.localPosition = new Vector3(screenPosition.x, screenPosition.y, 0f);
				particle.Play();
				playingHoldParticles.Add(reference, new ParticleSchedule
				{
					Particle = particle,
					ExpireAt = time + longParticlePersistDuration
				});
			}
		}
	
		public void PlayArcParticle(int colorId, LongNote reference, Vector3 worldPosition)
		{
			(Color, Color) arcParticleColor = Services.Skin.GetArcParticleColor(colorId);
			float time = Time.time;
			Vector2 screenPosition = ConvertToScreen(worldPosition);
			if (Settings.ClassicArcParticle.Value)
			{
				if (playingClassicArcParticles.ContainsKey(colorId))
				{
					ParticleSchedule schedule = playingClassicArcParticles[colorId];
					schedule.Particle.transform.localPosition = new Vector3(screenPosition.x, screenPosition.y, 0f);
					schedule.ExpireAt = time + longParticlePersistDuration;
					playingClassicArcParticles[colorId] = schedule;
				}
				else
				{
					Particle particle = classicArcParticlePool.Get();
					particle.transform.localPosition = new Vector3(screenPosition.x, screenPosition.y, 0f);
					particle.Play();
					playingClassicArcParticles.Add(colorId, new ParticleSchedule
					{
						Particle = particle,
						ExpireAt = time + longParticlePersistDuration
					});
				}
			}
			else if (playingArcParticles.ContainsKey(reference))
			{
				ParticleSchedule schedule2 = playingArcParticles[reference];
				schedule2.Particle.ApplyColor(arcParticleColor.Item1, arcParticleColor.Item2);
				schedule2.Particle.transform.localPosition = new Vector3(screenPosition.x, screenPosition.y, 0f);
				schedule2.ExpireAt = time + longParticlePersistDuration;
				playingArcParticles[reference] = schedule2;
			}
			else
			{
				Particle particle2 = arcParticlePool.Get();
				particle2.ApplyColor(arcParticleColor.Item1, arcParticleColor.Item2);
				particle2.transform.localPosition = new Vector3(screenPosition.x, screenPosition.y, 0f);
				particle2.Play();
				playingArcParticles.Add(reference, new ParticleSchedule
				{
					Particle = particle2,
					ExpireAt = time + longParticlePersistDuration
				});
			}
		}
	
		public void SetTapParticleSkin(Texture particleTexture)
		{
			tapParticle.GetComponent<ParticleSystemRenderer>().material.mainTexture = particleTexture;
		}
	
		public void SetTapSfxParticleSkin(Texture particleTexture)
		{
			tapSfxParticle.GetComponent<ParticleSystemRenderer>().material.mainTexture = particleTexture;
		}
	
		public void SetHoldParticleSkin(Color colorMin, Color colorMax, Gradient fromGradient, Gradient toGradient, Color colorGrid)
		{
			ParticleSystem holdParticleSystem = holdNoteParticlePrefab.GetComponent<ParticleSystem>();
			ParticleSystem.MainModule holdMain = holdParticleSystem.main;
			ParticleSystem.ColorOverLifetimeModule holdColorOverLifetime = holdParticleSystem.colorOverLifetime;
			holdMain.startColor = new ParticleSystem.MinMaxGradient(colorMin, colorMax);
			holdColorOverLifetime.color = new ParticleSystem.MinMaxGradient(fromGradient, toGradient);
			holdParticleSystem.GetComponentInChildren<SpriteRenderer>().color = colorGrid;
			Pools.Destroy<Particle>("holdparticle");
			holdParticlePool = Pools.New<Particle>("holdparticle", holdNoteParticlePrefab, longNoteParticleParent, holdParticlePoolCount);
			playingHoldParticles.Clear();
	
			ParticleSystem classicArcParticleSystem = classicArcNoteParticlePrefab.GetComponent<ParticleSystem>();
			ParticleSystem.MainModule classicArcMain = classicArcParticleSystem.main;
			ParticleSystem.ColorOverLifetimeModule classicArcColorOverLifetime = classicArcParticleSystem.colorOverLifetime;
			classicArcMain.startColor = new ParticleSystem.MinMaxGradient(colorMin, colorMax);
			classicArcColorOverLifetime.color = new ParticleSystem.MinMaxGradient(fromGradient, toGradient);
			classicArcParticleSystem.GetComponentInChildren<SpriteRenderer>().color = colorGrid;
			Pools.Destroy<Particle>("oldarcparticle");
			classicArcParticlePool = Pools.New<Particle>("oldarcparticle", classicArcNoteParticlePrefab, longNoteParticleParent, arcParticlePoolCount);
			playingClassicArcParticles.Clear();
		}
	
		private void Awake()
		{
			tapParticle = Object.Instantiate(tapParticlePrefab, gameplayCamera.transform).GetComponent<Particle>();
			tapSfxParticle = Object.Instantiate(tapSfxParticlePrefab, gameplayCamera.transform).GetComponent<Particle>();
			PerfectMaterial = Object.Instantiate(perfectMaterial);
			GoodMaterial = Object.Instantiate(goodMaterial);
			MissMaterial = Object.Instantiate(missMaterial);
	
			perfectTextParticle = Object.Instantiate(textParticlePrefab, gameplayCamera.transform).GetComponent<Particle>();
			perfectTextParticle.ApplyMaterial(perfectMaterial);
			goodTextParticle = Object.Instantiate(textParticlePrefab, gameplayCamera.transform).GetComponent<Particle>();
			goodTextParticle.ApplyMaterial(goodMaterial);
			missTextParticle = Object.Instantiate(textParticlePrefab, gameplayCamera.transform).GetComponent<Particle>();
			missTextParticle.ApplyMaterial(missMaterial);
	
			arcNoteParticlePrefab = Object.Instantiate(arcNoteParticlePrefab, transform);
			classicArcNoteParticlePrefab = Object.Instantiate(classicArcNoteParticlePrefab, transform);
			holdNoteParticlePrefab = Object.Instantiate(holdNoteParticlePrefab, transform);
	
			arcParticlePool = Pools.New<Particle>("arcparticle", arcNoteParticlePrefab, longNoteParticleParent, arcParticlePoolCount);
			classicArcParticlePool = Pools.New<Particle>("oldarcparticle", classicArcNoteParticlePrefab, longNoteParticleParent, arcParticlePoolCount);
			holdParticlePool = Pools.New<Particle>("holdparticle", holdNoteParticlePrefab, longNoteParticleParent, holdParticlePoolCount);
	
			perfectMaterialTexture = new ExternalTexture(PerfectMaterial.mainTexture, "Particles");
			goodMaterialTexture = new ExternalTexture(GoodMaterial.mainTexture, "Particles");
			missMaterialTexture = new ExternalTexture(MissMaterial.mainTexture, "Particles");
			arcParticleTexture = new ExternalTexture(arcNoteParticlePrefab.GetComponent<ParticleSystemRenderer>().material.mainTexture, "Particles");
			holdParticleTexture = new ExternalTexture(holdNoteParticlePrefab.GetComponent<ParticleSystemRenderer>().material.mainTexture, "Particles");
	
			Settings.LateEarlyTextPosition.OnValueChanged.AddListener(OnLateEarlyPositionSettings);
			OnLateEarlyPositionSettings(Settings.LateEarlyTextPosition.Value);
	
			// The async kickoff wrapper faults through UniTask.FromException,
			// matching the inlined method-builder path observed in the native Awake.
			UniTask loadTask;
			try
			{
				loadTask = LoadExternalParticleSkin();
			}
			catch (System.Exception ex)
			{
				loadTask = UniTask.FromException(ex);
			}
			loadTask.Forget();
		}
	
		/// <summary>Maps the saved LateEarlyTextPosition option (1 = top, 2 = bottom, anything else = center) to the early/late text anchor height.</summary>
		private void OnLateEarlyPositionSettings(int positionOption)
		{
			float y;
			switch (positionOption)
			{
				case 1:
					y = 0.9f;
					break;
				case 2:
					y = 0.25f;
					break;
				default:
					y = 0.5f;
					break;
			}
			earlyLateTransform.anchorMin = new Vector2(earlyLateTransform.anchorMin.x, y);
			earlyLateTransform.anchorMax = new Vector2(earlyLateTransform.anchorMax.x, y);
		}
	
		private async UniTask LoadExternalParticleSkin()
		{
			await perfectMaterialTexture.Load();
			await goodMaterialTexture.Load();
			await missMaterialTexture.Load();
			await arcParticleTexture.Load();
	
			PerfectMaterial.mainTexture = perfectMaterialTexture.Value;
			GoodMaterial.mainTexture = goodMaterialTexture.Value;
			MissMaterial.mainTexture = missMaterialTexture.Value;
			arcNoteParticlePrefab.GetComponent<ParticleSystemRenderer>().material.mainTexture = arcParticleTexture.Value;
			holdNoteParticlePrefab.GetComponent<ParticleSystemRenderer>().material.mainTexture = holdParticleTexture.Value;
		}
	
		private void OnDestroy()
		{
			Pools.Destroy<Particle>("arcparticle");
			perfectMaterialTexture.Unload();
			goodMaterialTexture.Unload();
			missMaterialTexture.Unload();
			arcParticleTexture.Unload();
			Object.Destroy(PerfectMaterial);
			Object.Destroy(GoodMaterial);
			Object.Destroy(MissMaterial);
			Settings.LateEarlyTextPosition.OnValueChanged.RemoveListener(OnLateEarlyPositionSettings);
		}
	
		private Vector2 ConvertToScreen(Vector3 world)
		{
			Vector3 viewportPosition = gameplayCamera.WorldToViewportPoint(world);
			Rect rect = screenParticlesRect.rect;
			return new Vector2(viewportPosition.x * rect.width, viewportPosition.y * rect.height);
		}
	
		private Vector3 ConvertToScreenWorld(Vector3 world)
		{
			Vector3 viewportPosition = gameplayCamera.WorldToViewportPoint(world);
			viewportPosition.z = 100f;
			return gameplayCamera.ViewportToWorldPoint(viewportPosition);
		}
	
		private void SetOffsetNumber(char[] charArray, int value, out int length)
		{
			charArray.SetNumberDigitsToArray(value, out length);
			if (value >= 0)
			{
				length++;
				charArray[charArray.Length - length] = '+';
			}
			if (charArray.Length > 3)
			{
				for (int i = 3; i < charArray.Length; i++)
				{
					charArray[i - 3] = charArray[i];
				}
			}
			charArray[charArray.Length - 3] = ' ';
			charArray[charArray.Length - 2] = 'm';
			charArray[charArray.Length - 1] = 's';
			length += 3;
		}
	
		public ParticleService()
		{
			offsetCharArray = new char[8];
			playingArcParticles = new Dictionary<LongNote, ParticleSchedule>(4);
			playingClassicArcParticles = new Dictionary<int, ParticleSchedule>(4);
			playingHoldParticles = new Dictionary<LongNote, ParticleSchedule>(6);
			arcParticlesToPrune = new List<LongNote>();
			classicArcParticlesToPrune = new List<int>();
			holdParticlesToPrune = new List<LongNote>();
		}
	}
	
}
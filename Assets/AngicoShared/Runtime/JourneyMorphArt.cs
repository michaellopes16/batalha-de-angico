using UnityEngine;
namespace Angico.PixelWorld {
public sealed class JourneyMorphArt:ScriptableObject {
 public int rendererIndex;public Sprite[] pixelMale,pixelFemale,drawnMale,drawnFemale;public GameObject[] models;public AnimationClip[] idle;public Sprite[] portraits;public AudioClip celebration;
}
}

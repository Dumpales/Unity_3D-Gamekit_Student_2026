using UnityEngine;
using FMOD.Studio;
using FMODUnity;

[CreateAssetMenu(fileName = "CharacterAudioData", menuName = "Scriptable Objects/CharacterAudioData")]
public class CharacterAudioData : ScriptableObject
{
  [Header("Movement sounds")]
  public EventReference footStepEvent;
  public EventReference jumpEvent;
  public EventReference landEvent;
  
  [Header("Attack sounds")]
  public EventReference meleeEvent;
  public EventReference rangedEvent;
  
  [Header("Damage sounds")]
  public EventReference damageEvent;
}

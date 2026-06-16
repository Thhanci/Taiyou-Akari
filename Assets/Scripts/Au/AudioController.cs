using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioController : MonoBehaviour
{
    [SerializeField] AudioSource BgmAudio;
    [SerializeField] AudioSource SfxAudio;//Special Effects Cinematography

    public AudioClip bgm;   //clip     n.夹子，别针；音频片段 (Audio Clip)
    public AudioClip explode;
    public AudioClip playerAttack1;
    public AudioClip playerAttack2;
    public AudioClip PlayerAttack3;
    public AudioClip skeletonHurt1;
    public AudioClip skeletonHurt2;
    public AudioClip skeletonHurt3;
    public AudioClip skeletonHurt4;
    public AudioClip cakeInsectHurt1;
    public AudioClip cakeInsectHurt2;
    public AudioClip fire;       //ignite
    public AudioClip chill;

    //[Header("SFX 音量（0~1，在 AudioController 上统一调）")]
    [SerializeField] private float SfxChillVolume = 0.05f;
    [SerializeField] private float SfxSkeletonHurtVolume = 0.05f;
    [SerializeField] private float SfxCakeInsectHurtVolume = 0.05f;
    [SerializeField] private float SfxPlayerAttackVolume = 0.05f;
    [SerializeField] private float SfxExplodeVolume = 1f;

    private void Start()
    {
        BgmAudio.clip = bgm;
        BgmAudio.loop = true;
        BgmAudio.Play();
    }

    public void PlayerSfx(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null || SfxAudio == null)
            return;
        SfxAudio.PlayOneShot(clip, volumeScale);
    }

    // 被寒冷（chill）时：在持续秒数里每隔一小段时间播一次 chill
    public void ChillSfxForDuration(float seconds)
    {
        if (chill == null || SfxAudio == null)
            return;
        CancelInvoke("ChillSfxTick");
        CancelInvoke("ChillSfxStop");
        InvokeRepeating("ChillSfxTick", 0f, 0.35f);
        Invoke("ChillSfxStop", seconds);
    }

    void ChillSfxTick()
    {
        PlayerSfx(chill, SfxChillVolume);
    }

    void ChillSfxStop()
    {
        CancelInvoke("ChillSfxTick");
    }

    // 骷髅受击：从 4 段里随机播一段，音量用 SfxSkeletonHurtVolume
    public void PlayRandomSkeletonHurtSfx()
    {
        int r = Random.Range(0, 4);
        AudioClip clip;
        switch (r)
        {
            case 0:
                clip = skeletonHurt1;
                break;
            case 1:
                clip = skeletonHurt2;
                break;
            case 2:
                clip = skeletonHurt3;
                break;
            default:
                clip = skeletonHurt4;
                break;
        }
        PlayerSfx(clip, SfxSkeletonHurtVolume);
    }

    // 蛋糕虫受击：从 2 段里随机播一段，音量用 SfxCakeInsectHurtVolume
    public void PlayRandomCakeInsectHurtSfx()
    {
        AudioClip clip = Random.Range(0, 2) == 0 ? cakeInsectHurt1 : cakeInsectHurt2;
        PlayerSfx(clip, SfxCakeInsectHurtVolume);
    }

    // 玩家普攻 0/1/2 段，音量用 SfxPlayerAttackVolume
    public void PlayPlayerMeleeAttackSfx(int comboCounter)
    {
        AudioClip clip = null;
        switch (comboCounter)
        {
            case 0:
                clip = playerAttack1;
                break;
            case 1:
                clip = playerAttack2;
                break;
            case 2:
                clip = PlayerAttack3;
                break;
        }
        PlayerSfx(clip, SfxPlayerAttackVolume);
    }

    // 爆炸等，音量用 SfxExplodeVolume
    public void PlayExplodeSfx()
    {
        PlayerSfx(explode, SfxExplodeVolume);
    }
}


/*

AudioClip clip = randomIndex switch
{
    0 => skeletonHurt1,
    1 => skeletonHurt2,
    2 => skeletonHurt3,
    _ => skeletonHurt4
};
部分	含义
randomIndex	用于判断的值（0, 1, 2, 或其他）
switch	开启条件判断
0 => skeletonHurt1	如果 randomIndex == 0，返回 skeletonHurt1
1 => skeletonHurt1	如果 randomIndex == 1，返回 skeletonHurt2
2 => skeletonHurt1	如果 randomIndex == 2，返回 skeletonHurt3
_ => skeletonHurt4	其他任何值（_ 表示默认），返回 skeletonHurt4
;	结束语句，把选中的值存入 clip 变量
等价的传统写法
csharp
AudioClip clip;

if (randomIndex == 0)
    clip = skeletonHurt1;
else if (randomIndex == 1)
    clip = skeletonHurt2;
else if (randomIndex == 2)
    clip = skeletonHurt3;
else
    clip = skeletonHurt4;
另一个等价写法（switch 语句）
csharp
AudioClip clip;

switch (randomIndex)
{
    case 0:
        clip = skeletonHurt1;
        break;
    case 1:
        clip = skeletonHurt2;
        break;
    case 2:
        clip = skeletonHurt3;
        break;
    default:
        clip = skeletonHurt4;
        break;
}
 */
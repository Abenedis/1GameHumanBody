using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Воспроизводит звук при клике только по тем кнопкам, которые перечислены в списке Buttons.
/// Повесь на любой объект, назначь Click Sound и перетащи сюда нужные кнопки.
/// </summary>
public class ButtonClickSound : MonoBehaviour
{
    [SerializeField] private AudioClip clickSound;
    [SerializeField] [Range(0f, 1f)] private float volume = 1f;
    [Tooltip("Только у этих кнопок при клике будет звук. Перетащи сюда нужные кнопки из иерархии.")]
    [SerializeField] private Button[] buttons;

    private void Start()
    {
        if (clickSound == null || buttons == null) return;
        foreach (Button b in buttons)
        {
            if (b != null)
                b.onClick.AddListener(PlayClick);
        }
    }

    private void PlayClick()
    {
        if (clickSound == null) return;
        AudioSource.PlayClipAtPoint(clickSound, Camera.main != null ? Camera.main.transform.position : Vector3.zero, volume);
    }
}

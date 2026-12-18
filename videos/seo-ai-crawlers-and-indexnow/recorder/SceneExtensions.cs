using Microsoft.Playwright;

namespace Recorder;

public static class SceneExtensions
{
    /// <summary>
    /// Scrolls the nearest scrolling ancestor of a locator, smoothly, by dy pixels (a huge value goes to the end,
    /// a huge negative one to the start).
    /// </summary>
    public static async Task ScrollPreviewAsync(this Scene scene, ILocator anchor, double dy)
    {
        await anchor.EvaluateAsync("""
            (el, dy) => {
              let node = el;
              while (node && node !== document.documentElement) {
                const style = getComputedStyle(node);
                if (/(auto|scroll)/.test(style.overflowY) && node.scrollHeight > node.clientHeight + 4) break;
                node = node.parentElement;
              }
              if (!node || node === document.documentElement) node = document.scrollingElement;
              const top = Math.abs(dy) >= 99999 ? (dy > 0 ? node.scrollHeight : 0) : node.scrollTop + dy;
              node.scrollTo({ top, behavior: 'smooth' });
            }
            """, dy);
        await scene.PauseAsync(900);
    }
}

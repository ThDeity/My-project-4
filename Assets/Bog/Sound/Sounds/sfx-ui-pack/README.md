# UI SFX Pack - 8-bit Game Sound Effects

**30 条** 程序化生成的 8-bit UI 音效, 6 大类各 5 条变体。

## 分类

| 类型 | 文件 | 描述 | 时长 |
|---|---|---|---|
| **click** | `click-01..05.wav` | 短点击 (按钮/菜单) | 30-500ms |
| **hover** | `hover-01..05.wav` | 悬停反馈 (UI 高亮) | 30-500ms |
| **coin** | `coin-01..05.wav` | 收集金币/道具 | 30-500ms |
| **win** | `win-01..05.wav` | 胜利/通关 | 30-500ms |
| **lose** | `lose-01..05.wav` | 失败/Game Over | 30-500ms |
| **jingle** | `jingle-01..05.wav` | 成就/升级/解锁 | 30-500ms |

## 集成示例

```javascript
// Howler.js
const sounds = {
  click01: new Howl({ src: ['assets/sfx-ui-pack/click-01.wav'] }),
  coin03:  new Howl({ src: ['assets/sfx-ui-pack/coin-03.wav'] }),
};
sounds.click01.play();
```

## 重新生成

```bash
python3 scripts/gen_chiptune.py  # 重新生成所有 SFX
```

可改 sfx_click/sfx_hover 等函数, 调频率/时长/包络参数。

## License

CC0 1.0 - Public Domain.

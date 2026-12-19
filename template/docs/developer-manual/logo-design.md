# Logo Design

This article covers the brand assets in [`design/`](../../design/): what exists, how the variants relate to each other, and the rules for using them.

A freshly generated project ships a placeholder logo: a browser window with the Angular logo and C# in it. It is generic on purpose, so that the read me works from the first commit. Replace it with the project's own logo whenever there is one, and rewrite this article to match (see [replacing the placeholder](#replacing-the-placeholder)).

## Concept

A web app is a page in a browser, so the mark is a browser window. Its title bar carries the red, yellow, and green controls of a desktop window, and its page names the two halves of the project: the Angular logo for the web app, and C# for the web API.

## Color

The title bar is a gradient from `#512bd4`, the brand color of .NET, the platform of the web API, to `#6c00f5`, the violet the gradient of the Angular logo ends in, so that the window ties the two halves together. The C# is set in the green of the C# library project template's logo, which is built around `#178600`, the color the repository host uses for C#. Each token has a light value, for a light background, and a dark value, for a dark background. In the dark variant, the outline and the page are dark too, so that only the title bar, the Angular logo, and the C# stand out against a dark background:

| Token     | Light                  | Dark                   | Used for                                       |
| --------- | ---------------------- | ---------------------- | ---------------------------------------------- |
| Title bar | `#512bd4` to `#6c00f5` | `#512bd4` to `#6c00f5` | The title bar, from left to right              |
| Ink       | `#1e1446`              | `#3b3170`              | The outline of the window and of its title bar |
| Page      | `#f8f6ff`              | `#15112b`              | The fill of the window                         |
| Close     | `#c4251f`              | `#c4251f`              | The first control                              |
| Minimize  | `#febc2e`              | `#febc2e`              | The second control                             |
| Zoom      | `#28c840`              | `#28c840`              | The third control                              |
| Green     | `#1a7f1a`              | `#6fd36a`              | The C#                                         |

The yellow and the green of the controls are those of macOS. The red is darker than the one of macOS, `#ff5f57`, which would not stand out against the gradient of the title bar.

The Angular logo keeps its own gradient in both variants, because Angular's brand guidelines allow it only in black, in white, or in its official gradients.

## Typography

The mark has no typeface. The C# is drawn as strokes rather than set in a font, so the files depend on no installed font. Wherever the mark appears together with the product name, the name is plain text set by the surrounding page, never part of an image, because the name differs from project to project while the images do not.

## The Mark

All files share a 64 by 64 viewbox:

- **The window** is a rectangle from `(6, 10)` to `(58, 54)` with a corner radius of `6`, filled with the page color, and outlined with ink at a stroke width of `2.5`, which is drawn last, so that it covers the edges of everything inside it.
- **The title bar** is the top of the window, down to `y = 22`, filled with its gradient, which runs from `(6, 10)` to `(58, 22)`, and closed off by a line in ink at the same stroke width: `M6 22 L6 16 A6 6 0 0 1 12 10 L52 10 A6 6 0 0 1 58 16 L58 22 Z`.
- **The controls** are circles of radius `2`, centered at `y = 16`, the middle of the title bar: the close control at `x = 13`, the minimize control at `x = 19`, and the zoom control at `x = 25`.
- **The Angular logo** is the gradient icon of the Angular press kit, whose viewbox is 223 by 236, scaled by `0.07627` to a height of `18` and translated by `(9.8, 29)`.
- **The C#** is drawn in green at a stroke width of `2.5` with round caps. The `C` is an arc of radius `4.75` around `(36.1, 38)`, open to the right between `-45°` and `45°`. The `#` consists of two slanted strokes from `y = 32.5` to `y = 43.5` and two horizontal strokes at `y = 35.8` and `y = 40.2`, from `x = 43` to `x = 53`.
- **Centering:** the window is centered on the viewbox, at `(32, 32)`, and the Angular logo and the C# are centered on its page, at `y = 38`, the middle between the title bar and the bottom of the window.

## Variants and Files

Vector masters live in [`design/`](../../design/) and are the source of truth. The copies the read me references live in [`docs/assets/`](../assets/README.md). Nothing regenerates the copies automatically, so update them by hand whenever a master changes:

- **The mark**, `mark-light.svg` and `mark-dark.svg`, for the read me header.

The read me copies, `header-logo-*.svg`, are the masters cropped to the drawing, with `viewBox="4.5 8.5 55 47"`, and are 40 pixels high, so that the window fills the height of the title rather than floating in the empty margin of the 64-unit canvas.

## Using the Logo on the Repository Host

The rule that catches everyone: **a repository host strips SVG filter effects when an SVG is rendered through an `<img>` element.** The placeholder uses no filter, only flat colors and the linear gradients of the Angular logo, which are no filter effect, which is why its copies can stay SVG. A logo that relies on a filter has to be baked to PNG before it can appear in a read me, and its copies in `docs/assets/images/` become PNG files.

Light and dark variants are selected with the host's own URL-suffix convention, `#gh-dark-mode-only` and `#gh-light-mode-only`, on two images, so the filter rule above applies to them.

The read me header writes that pair as two `<img>` elements rather than Markdown images, because a Markdown image sits on the baseline of the title and towers over it. `align="top"` with `height="40"` makes the logo exactly as tall as the line box of the host's top-level heading, whose font size of `2em` at a line height of `1.25` comes to 40 pixels, so the logo is centered on the title text without making the line any taller. A replacement logo keeps both attributes, and its read me copies are cropped to the drawing and kept 40 pixels high.

## Replacing the Placeholder

1. Put the new vector masters into [`design/`](../../design/), keeping the file names, or update [`design/README.md`](../../design/README.md) along with them.
2. Replace the copies in [`docs/assets/`](../assets/README.md), baking them to PNG if the logo uses filter effects.
3. Rewrite the sections of this article above, so that the concept, the palette, and the geometry of the new logo are on record.
4. Remove the attribution of the Angular logo from [`design/README.md`](../../design/README.md#attribution) and from the license section of the [read me](../../README.md#license), unless the new logo still contains it.

An update from the template never touches the logo files or this article, so a replaced logo stays replaced, even when its file names or formats change.

## Dos and Don'ts

- **Do** keep the clear space around the mark that the master files already build in.
- **Do** use the variant built for the background it sits on, rather than recoloring one by hand.
- **Don't** stretch, rotate, recolor, or add effects to the mark. That goes for the Angular logo in particular, whose brand guidelines allow it only in black, in white, or in its official gradients.
- **Don't** put the product name into an image. It is text wherever the mark appears.

## Related

- [Documentation assets](../assets/README.md) — the copies and where each one is used.
- [Attribution](../../design/README.md#attribution) — the license of the Angular logo in the placeholder.
- [Architecture](architecture.md) — where `design/` sits in the repository.

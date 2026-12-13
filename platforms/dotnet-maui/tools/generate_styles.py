"""
Generates Styles/StyleOne.xaml, StyleTwo.xaml and StyleThree.xaml (+ code-behind) for the MAUI kit
from the shared design tokens, so every style has exactly the same keys.

    python tools/generate_styles.py

Source of truth: <repo>/shared/design-tokens/auth-wireframe-tokens.json
Template:        tools/StyleTemplate.xaml.txt   ({{TokenName}} placeholders)
"""
import json
import pathlib
import re

HERE = pathlib.Path(__file__).resolve().parent
REPO = HERE.parents[2]
TOKENS = REPO / "shared" / "design-tokens" / "auth-wireframe-tokens.json"
TEMPLATE = HERE / "StyleTemplate.xaml.txt"
OUT = HERE.parent / "src" / "AuthWireframeKit.Maui" / "Styles"


def to_xaml(key, value):
    if isinstance(value, dict):  # thickness {horizontal, vertical}
        return f"{value['horizontal']},{value['vertical']}"
    if key == "AuthAvatarShape":
        return {"rectangle": "Rectangle", "ellipse": "Ellipse"}[value]
    if key.endswith("FontWeight"):
        return "Bold" if value == "bold" else "None"
    return str(value)


def main():
    data = json.loads(TOKENS.read_text(encoding="utf-8"))
    template = TEMPLATE.read_text(encoding="utf-8")
    for name, style in data["styles"].items():
        values = {"description": style["description"]}
        for group in ("color", "shape", "spacing", "typography"):
            for key, value in style[group].items():
                values[key] = to_xaml(key, value)

        text = template.replace("__NAME__", name)
        text = re.sub(r"\{\{(\w+)\}\}", lambda m: values[m.group(1)], text)  # KeyError = token missing in JSON

        (OUT / f"{name}.xaml").write_text(text, encoding="utf-8", newline="\n")
        (OUT / f"{name}.xaml.cs").write_text(
            "namespace AuthWireframeKit.Maui.Styles;\n\n"
            f"/// <summary>{style['description']}</summary>\n"
            f"public partial class {name} : ResourceDictionary\n{{\n"
            f"    public {name}()\n    {{\n        InitializeComponent();\n    }}\n}}\n",
            encoding="utf-8", newline="\n")
        print(f"wrote {name}.xaml")


if __name__ == "__main__":
    main()

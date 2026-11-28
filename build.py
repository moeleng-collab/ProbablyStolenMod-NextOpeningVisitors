from pathlib import Path
import shutil
import subprocess
import sys

root = Path(__file__).resolve().parents[2]
project = Path(__file__).resolve().parent
sdk = root / ".port-tools" / "dotnet" / "sdk" / "8.0.427"
csc = sdk / "Roslyn" / "bincore" / "csc.dll"
managed = root / "Probably Stolen_Data" / "Managed"
out_dir = project / "build"
out_dir.mkdir(exist_ok=True)
install_enabled = "--no-install" not in sys.argv
out = out_dir / "NextOpeningVisitors.dll"

args = [
    str(root / ".port-tools" / "dotnet" / "dotnet.exe"),
    str(csc),
    "-nologo",
    "-target:library",
    "-platform:anycpu",
    "-langversion:latest",
    "-nullable:enable",
    "-optimize+",
    "-deterministic+",
    f"-out:{out}",
    f"-pdb:{out_dir / 'NextOpeningVisitors.pdb'}",
    "-debug:portable",
]
args.extend(f"-reference:{path}" for path in sorted(managed.glob("*.dll")))
args.extend(str(path) for path in sorted((project / "src").rglob("*.cs")))
args.append(str(project / "Properties" / "AssemblyInfo.cs"))
subprocess.run(args, check=True, cwd=root)

if not install_enabled:
    print(f"Built without install: {out}")
else:
    install = root / "Mods" / "NextOpeningVisitors"
    install.mkdir(parents=True, exist_ok=True)
    shutil.copy2(out, install / out.name)
    shutil.copy2(project / "manifest.xml", install / "manifest.xml")
    textures_src = project / "Textures"
    textures_dst = install / "Textures"
    if textures_src.exists():
        if textures_dst.exists():
            shutil.rmtree(textures_dst)
        shutil.copytree(textures_src, textures_dst)
    print(f"Built and installed: {install}")

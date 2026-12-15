"""Confined VectorCraft MCP with new-file-only exports on Windows."""
import json
import os
from pathlib import Path
import subprocess
import sys
from tempfile import TemporaryDirectory

sys.dont_write_bytecode = True

from photocraft_mcp import exchange, fail, send

ROOT = Path("F:/Downloads")
WORK = ROOT / "_LIMITLESS_VectorCraft"
CLI = "E:/Program Files/VectorCraft/vectorcraft-0.25.3-windows-x64-portable/vectorcraft-cli.exe"
READ_EDIT = {
    "agent_folders", "command_list", "list_commands", "doc_inspect", "inspect_document",
    "render_preview", "open_file", "draw_path", "draw_shape", "set_paint", "add_text",
    "apply_effect", "pathfinder", "transform", "create_graph", "text_wrap", "undo", "redo",
}
WRITE = {"save_file", "export"}
TOOLS = READ_EDIT | WRITE


def target_path(raw):
    if not isinstance(raw, str) or not raw:
        raise ValueError("Specify an explicit new output filename in the VectorCraft work folder.")
    path = Path(raw)
    if not path.is_absolute():
        path = ROOT / path
    if any(":" in part for part in path.parts[1:]):
        raise ValueError("Alternate data streams are disabled.")
    path = path.resolve()
    if not path.is_relative_to(WORK) or path == WORK:
        raise ValueError("Output must stay under F:/Downloads/_LIMITLESS_VectorCraft.")
    if path.suffix.lower() not in {".svg", ".png", ".vectorcraft"}:
        raise ValueError("Supported protected outputs: SVG, PNG, .vectorcraft.")
    if os.path.lexists(path):
        raise FileExistsError("Existing file preserved. Choose a new name.")
    return path


def handle(server, request):
    method = request.get("method")
    params = request.get("params", {})
    if method == "tools/call" and params.get("name") not in TOOLS:
        raise ValueError("This tool is not available in the protected VectorCraft session.")
    if method == "tools/call" and params["name"] in WRITE:
        args = params.get("arguments", {})
        target = target_path(args.get("path"))
        if params["name"] == "export" and args.get("format") not in (None, target.suffix[1:]):
            raise ValueError("Export format must match the filename.")
        with TemporaryDirectory(prefix="write-", dir=WORK) as tmp:
            stage = Path(tmp) / target.name
            args["path"] = str(stage)
            reply = exchange(server, request)
            if "error" not in reply and not reply.get("result", {}).get("isError"):
                # On Windows rename refuses to replace a file, including a concurrent output.
                os.rename(stage, target)
                for item in reply.get("result", {}).get("content", []):
                    if item.get("type") == "text":
                        item["text"] = item["text"].replace(str(stage), str(target)).replace(
                            str(stage).replace("\\", "\\\\"), str(target).replace("\\", "\\\\")
                        )
            send(reply)
        return
    reply = exchange(server, request)
    if reply is not None:
        if method == "tools/list" and "result" in reply:
            reply["result"]["tools"] = [t for t in reply["result"]["tools"] if t["name"] in TOOLS]
        send(reply)


def main():
    if os.name != "nt" or ROOT.resolve() != ROOT or WORK.resolve() != WORK or not WORK.is_dir():
        raise RuntimeError("Expected regular Downloads and VectorCraft working directories.")
    sys.stdin.reconfigure(encoding="utf-8")
    env = dict(os.environ, VECTORCRAFT_NO_PREFS="1")
    server = subprocess.Popen(
        [CLI, "--safe-mode", "mcp", "--headless", "--automation-read-root", str(ROOT),
         "--automation-write-root", str(ROOT)], stdin=subprocess.PIPE, stdout=subprocess.PIPE,
        text=True, encoding="utf-8", env=env,
    )
    try:
        for line in sys.stdin:
            request = json.loads(line)
            try:
                handle(server, request)
            except (ValueError, OSError) as error:
                if "id" in request:
                    fail(request, error)
    finally:
        try:
            server.stdin.close()
        finally:
            try:
                server.wait(timeout=5)
            except subprocess.TimeoutExpired:
                server.kill()
                server.wait()


if __name__ == "__main__":
    main()

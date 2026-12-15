"""Run PhotoCraft stdio with Downloads roots and no replacement of existing files."""
import json
import os
from pathlib import Path
import subprocess
import sys
from tempfile import TemporaryDirectory

ROOT = Path("F:/Downloads")
WORK = ROOT / "_LIMITLESS_PhotoCraft"
CLI = "E:/Program Files/PhotoCraft/photocraft-cli.exe"
FILE_WRITERS = {"doc_save", "doc_export"}
BULK_WRITERS = {"doc_export_layers", "doc_export_data_sets"}


def output_path(raw):
    if not isinstance(raw, str) or not raw:
        raise ValueError("An explicit path under _LIMITLESS_PhotoCraft is required.")
    path = Path(raw)
    if not path.is_absolute():
        path = ROOT / path
    if any(":" in component for component in path.parts[1:]):
        raise ValueError("Alternate data streams are not allowed.")
    path = path.resolve()
    if not path.is_relative_to(WORK) or path == WORK:
        raise ValueError("PhotoCraft output must be under F:/Downloads/_LIMITLESS_PhotoCraft.")
    return path


def send(message):
    print(json.dumps(message), flush=True)


def fail(request, error):
    send({"jsonrpc": "2.0", "id": request["id"], "result": {
        "isError": True, "content": [{"type": "text", "text": str(error)}],
    }})


def run_request(server, request):
    params = request.get("params", {})
    tool = params.get("name") if request.get("method") == "tools/call" else None
    args = params.get("arguments", {})
    if tool in FILE_WRITERS:
        target = output_path(args.get("path"))
        if os.path.lexists(target):
            raise FileExistsError("Existing file preserved. Choose a new filename.")
        with TemporaryDirectory(prefix="save-", dir=WORK) as stage:
            staged = Path(stage) / target.name
            args["path"] = str(staged)
            response = exchange(server, request)
            result = response.get("result", {})
            if "error" not in response and not result.get("isError"):
                # Windows os.rename fails if the destination already exists.
                os.rename(staged, target)
                for item in result.get("content", []):
                    if item.get("type") == "text":
                        payload = json.loads(item["text"])
                        if "path" in payload:
                            payload["path"] = str(target)
                        item["text"] = json.dumps(payload)
            send(response)
    else:
        if tool in BULK_WRITERS:
            args["dir"] = str(output_path(args.get("dir")))
        if tool in {"command_run", "command_batch"}:
            steps = [args] if tool == "command_run" else args.get("steps", [])
            for step in steps:
                command = step.get("id", "")
                if command.startswith("file."):
                    raise ValueError("Use the scoped document save/export tools for file output.")
        response = exchange(server, request)
        if response is not None:
            send(response)


def exchange(server, request):
    server.stdin.write(json.dumps(request) + "\n")
    server.stdin.flush()
    if "id" not in request:
        return None
    for line in server.stdout:
        reply = json.loads(line)
        if reply.get("id") == request["id"] and ("result" in reply or "error" in reply):
            return reply
        send(reply)
    raise EOFError("PhotoCraft closed the stdio connection.")


def main():
    if os.name != "nt" or ROOT.resolve() != ROOT or WORK.resolve() != WORK or not WORK.is_dir():
        raise RuntimeError("Expected regular Downloads and PhotoCraft working directories on Windows.")
    env = dict(os.environ)
    for key in ("PHOTOCRAFT_CONTROL_PORT", "PHOTOCRAFT_CONTROL_TOKEN", "PHOTOCRAFT_CONTROL_TOKEN_FILE"):
        env.pop(key, None)
    server = subprocess.Popen(
        [CLI, "mcp", "--headless", "--no-gpu", "--automation-read-root", str(ROOT),
         "--automation-write-root", str(ROOT)], stdin=subprocess.PIPE, stdout=subprocess.PIPE,
        text=True, encoding="utf-8", env=env,
    )
    try:
        for line in sys.stdin:
            request = json.loads(line)
            try:
                run_request(server, request)
            except (ValueError, OSError) as error:
                if "id" in request:
                    fail(request, error)
    finally:
        server.stdin.close()
        try:
            server.wait(timeout=5)
        except subprocess.TimeoutExpired:
            server.kill()
            server.wait()


if __name__ == "__main__":
    main()

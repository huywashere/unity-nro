"""Serve a gzip-compressed Unity WebGL build for local browser testing."""

from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
import sys


class UnityHandler(SimpleHTTPRequestHandler):
    def guess_type(self, path):
        if path.endswith(".wasm.gz"):
            return "application/wasm"
        if path.endswith(".js.gz"):
            return "application/javascript"
        if path.endswith(".data.gz"):
            return "application/octet-stream"
        return super().guess_type(path)

    def end_headers(self):
        if self.path.split("?", 1)[0].endswith(".gz"):
            self.send_header("Content-Encoding", "gzip")
        self.send_header("Cache-Control", "no-store")
        super().end_headers()


if __name__ == "__main__":
    root = Path(sys.argv[1] if len(sys.argv) > 1 else "Builds/WebGLTouch").resolve()
    if not root.is_dir():
        raise SystemExit(f"WebGL build folder does not exist: {root}")
    UnityHandler.directory = str(root)
    # SimpleHTTPRequestHandler uses the constructor argument, not the class
    # attribute, to select the document root.
    from functools import partial
    handler = partial(UnityHandler, directory=str(root))
    server = ThreadingHTTPServer(("127.0.0.1", 8000), handler)
    print(f"Serving {root} at http://127.0.0.1:8000/", flush=True)
    server.serve_forever()

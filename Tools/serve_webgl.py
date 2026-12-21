"""Serve a gzip-compressed Unity WebGL build for local browser testing."""

from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from datetime import datetime, timezone
import select
import socket
import sys


class UnityHandler(SimpleHTTPRequestHandler):
    def do_POST(self):
        if self.path != "/debug-log":
            self.send_error(404)
            return
        try:
            length = int(self.headers.get("Content-Length", "0"))
        except ValueError:
            self.send_error(400)
            return
        if length <= 0 or length > 65536:
            self.send_error(413)
            return
        message = self.rfile.read(length).decode("utf-8", errors="replace")
        with (Path(self.directory) / "debug.log").open("a", encoding="utf-8") as log:
            log.write(datetime.now(timezone.utc).isoformat() + " " + message + "\n")
        self.send_response(204)
        self.end_headers()

    def do_GET(self):
        if self.path.split("?", 1)[0] == "/game-ws/":
            self.proxy_game_websocket()
            return
        super().do_GET()

    def proxy_game_websocket(self):
        if self.headers.get("Upgrade", "").lower() != "websocket":
            self.send_error(400, "WebSocket upgrade required")
            return
        try:
            upstream = socket.create_connection(("127.0.0.1", 8765), timeout=5)
        except OSError:
            self.send_error(502, "Local game bridge unavailable")
            return

        self.close_connection = True
        try:
            # Forward the browser handshake to the existing bridge. Preserve
            # Origin and WebSocket headers, but use the bridge's listening Host.
            request = ["GET /game-ws/ HTTP/1.1", "Host: 127.0.0.1:8765"]
            request.extend(f"{name}: {value}" for name, value in self.headers.items()
                           if name.lower() != "host")
            upstream.sendall(("\r\n".join(request) + "\r\n\r\n").encode("latin-1"))
            self.log_message("WebSocket tunnel opened for %s", self.headers.get("Origin"))
            upstream.settimeout(None)
            while True:
                readable, _, _ = select.select((self.connection, upstream), (), ())
                for source in readable:
                    data = source.recv(65536)
                    if not data:
                        return
                    target = upstream if source is self.connection else self.connection
                    target.sendall(data)
        except (ConnectionError, OSError):
            pass
        finally:
            upstream.close()

    def guess_type(self, path):
        if path.endswith(".wasm.gz"):
            return "application/wasm"
        if path.endswith(".js.gz"):
            return "application/javascript"
        if path.endswith(".data.gz"):
            return "application/octet-stream"
        return super().guess_type(path)

    def end_headers(self):
        path = self.path.split("?", 1)[0]
        if path.endswith(".gz"):
            self.send_header("Content-Encoding", "gzip")
        # Revalidate build files on each visit; unchanged files return 304 and
        # the browser reuses its local copy. HTML stays fresh while testing.
        self.send_header("Cache-Control", "no-store" if path.endswith("/") or path.endswith(".html") else "private, no-cache")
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

mergeInto(LibraryManager.library, {
  NroWebSocket_Open: function (urlPointer) {
    var url = UTF8ToString(urlPointer);
    var store = window.NroWebSockets || (window.NroWebSockets = { nextId: 1, entries: {} });
    var id = store.nextId++;
    var entry = { socket: null, state: 0, chunks: [], offset: 0, available: 0 };
    store.entries[id] = entry;
    try {
      var socket = new WebSocket(url);
      entry.socket = socket;
      socket.binaryType = 'arraybuffer';
      socket.onopen = function () { entry.state = 1; };
      socket.onerror = function () { entry.state = -1; };
      socket.onclose = function () { entry.state = entry.state === -1 ? -1 : 2; };
      socket.onmessage = function (event) {
        if (!(event.data instanceof ArrayBuffer)) return;
        var bytes = new Uint8Array(event.data);
        entry.chunks.push(bytes);
        entry.available += bytes.length;
      };
      // Empty binary frames keep the WebSocket tunnel active and are ignored by
      // the bridge; they never enter the NRO game protocol.
      entry.keepalive = setInterval(function () {
        if (socket.readyState === WebSocket.OPEN) socket.send(new Uint8Array(0));
      }, 20000);
    } catch (error) {
      entry.state = -1;
    }
    return id;
  },

  NroWebSocket_State: function (id) {
    var entry = window.NroWebSockets && window.NroWebSockets.entries[id];
    return entry ? entry.state : 2;
  },

  NroWebSocket_Available: function (id) {
    var entry = window.NroWebSockets && window.NroWebSockets.entries[id];
    return entry ? entry.available : 0;
  },

  NroWebSocket_Read: function (id, destination, maximum) {
    var entry = window.NroWebSockets && window.NroWebSockets.entries[id];
    if (!entry || maximum <= 0) return 0;
    var written = 0;
    while (written < maximum && entry.chunks.length) {
      var chunk = entry.chunks[0];
      var count = Math.min(maximum - written, chunk.length - entry.offset);
      HEAPU8.set(chunk.subarray(entry.offset, entry.offset + count), destination + written);
      written += count;
      entry.offset += count;
      entry.available -= count;
      if (entry.offset === chunk.length) {
        entry.chunks.shift();
        entry.offset = 0;
      }
    }
    return written;
  },

  NroWebSocket_Send: function (id, source, length) {
    var entry = window.NroWebSockets && window.NroWebSockets.entries[id];
    if (!entry || entry.state !== 1) return 0;
    entry.socket.send(HEAPU8.slice(source, source + length));
    return 1;
  },

  NroWebSocket_Close: function (id) {
    var store = window.NroWebSockets;
    var entry = store && store.entries[id];
    if (!entry) return;
    clearInterval(entry.keepalive);
    entry.socket.close();
    delete store.entries[id];
  }
});

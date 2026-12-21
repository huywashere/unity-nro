mergeInto(LibraryManager.library, {
  NroInput_Open: function (initialPointer, inputType, maxLength, captionPointer, owner, x, y, width, height, gameWidth, gameHeight) {
    var previous = window.NroWebInput;
    if (previous && previous.host) previous.host.remove();

    var container = document.getElementById("unity-container") || document.body;
    var host = document.createElement("div");
    host.id = "nro-web-input";
    if (owner === 1) {
      // Keep the real browser input on the game's painted field. A native
      // input receives Android's keyboard while Unity continues to draw it.
      var canvas = document.getElementById("unity-canvas");
      var scaleX = canvas.clientWidth / (gameWidth || canvas.width);
      var scaleY = canvas.clientHeight / (gameHeight || canvas.height);
      host.style.cssText = "position:absolute;z-index:1000;box-sizing:border-box;" +
        "left:" + (canvas.offsetLeft + x * scaleX) + "px;" +
        "top:" + (canvas.offsetTop + y * scaleY) + "px;" +
        "width:" + (width * scaleX) + "px;" +
        "height:" + (height * scaleY) + "px;";
    } else {
      host.style.cssText = "position:absolute;top:max(54px,env(safe-area-inset-top));left:50%;transform:translateX(-50%);z-index:1000;box-sizing:border-box;width:min(88%,420px);padding:10px;display:flex;gap:8px;align-items:center;background:#231b16;border:2px solid #d98439;border-radius:10px;box-shadow:0 4px 18px #0009;";
    }

    var input = document.createElement("input");
    input.type = inputType === 2 ? "password" : (inputType === 1 ? "tel" : "text");
    input.inputMode = inputType === 1 ? "numeric" : "text";
    input.value = UTF8ToString(initialPointer);
    input.maxLength = Math.max(1, maxLength);
    input.placeholder = owner === 1 ? "" : (UTF8ToString(captionPointer) || "Nhập nội dung");
    input.autocomplete = "off";
    input.spellcheck = false;
    input.setAttribute("autocapitalize", "off");
    input.style.cssText = owner === 1
      ? "display:block;box-sizing:border-box;width:100%;height:100%;padding:0;border:0;outline:0;background:transparent;color:transparent;-webkit-text-fill-color:transparent;caret-color:transparent;font:16px Arial,sans-serif;"
      : "flex:1;min-width:0;height:40px;box-sizing:border-box;padding:8px 10px;font:16px Arial,sans-serif;color:#222;background:#fff;border:1px solid #c27c45;border-radius:6px;";

    var button = document.createElement("button");
    button.type = "button";
    button.textContent = owner === 2 ? "Gửi" : "Xong";
    button.style.cssText = "height:40px;padding:0 14px;white-space:nowrap;font:bold 15px Arial,sans-serif;color:#fff;background:#ba521c;border:1px solid #efb176;border-radius:6px;";

    var state = { owner: owner, host: host, input: input, value: input.value, dirty: false, submitted: false };
    window.NroWebInput = state;
    input.addEventListener("input", function () {
      state.value = input.value;
      state.dirty = true;
    });
    var submit = function () {
      state.value = input.value;
      state.dirty = true;
      state.submitted = true;
      input.blur();
      host.remove();
    };
    input.addEventListener("keydown", function (event) {
      if (event.key === "Enter") {
        event.preventDefault();
        submit();
      }
    });
    button.addEventListener("click", submit);
    host.appendChild(input);
    if (owner !== 1) host.appendChild(button);
    container.appendChild(host);

    if (!window.NroWebInputOutsideHandler) {
      window.NroWebInputOutsideHandler = true;
      document.addEventListener("pointerdown", function (event) {
        var current = window.NroWebInput;
        if (current && current.host && current.host.isConnected && !current.host.contains(event.target)) {
          current.value = current.owner === 2 ? "" : current.input.value;
          current.dirty = true;
          current.host.remove();
          if (current.owner === 2) current.submitted = true;
        }
      }, true);
    }
    input.focus({ preventScroll: true });
    if (navigator.virtualKeyboard && navigator.virtualKeyboard.show) {
      try { navigator.virtualKeyboard.show(); } catch (_) {}
    }
  },

  NroInput_HasChange: function (owner) {
    var state = window.NroWebInput;
    return state && state.owner === owner && state.dirty ? 1 : 0;
  },

  NroInput_Read: function (owner) {
    var state = window.NroWebInput;
    if (!state || state.owner !== owner) return stringToNewUTF8("");
    state.dirty = false;
    return stringToNewUTF8(state.value);
  },

  NroInput_IsSubmitted: function (owner) {
    var state = window.NroWebInput;
    if (!state || state.owner !== owner || !state.submitted) return 0;
    state.submitted = false;
    return 1;
  },

  NroInput_Close: function (owner) {
    var state = window.NroWebInput;
    if (state && state.owner === owner && state.host) state.host.remove();
  }
});

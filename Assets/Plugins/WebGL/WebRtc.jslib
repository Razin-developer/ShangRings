// Peer-to-peer data channels for the co-op (WebGL only). Signalling goes through the existing relay; if the channel never opens the game keeps using the relay.
var WebRtcLib = {
  RtcReset: function () {
    var r = window.__rtc;
    if (r && r.pc) { try { r.pc.close(); } catch (e) {} }
    window.__rtc = { pc: null, fast: null, rel: null, q: [], sig: null, open: 0, host: false };
  },
  RtcStart: function (host) {
    var r = window.__rtc;
    if (!r || r.pc || typeof RTCPeerConnection === 'undefined') return;
    r.host = !!host;
    var pc = new RTCPeerConnection({ iceServers: [{ urls: 'stun:stun.l.google.com:19302' }, { urls: 'stun:stun1.l.google.com:19302' }] });
    r.pc = pc;
    function wire(ch) {
      ch.onmessage = function (e) { r.q.push(e.data); };
      ch.onopen = function () { if (r.fast && r.rel && r.fast.readyState === 'open' && r.rel.readyState === 'open') r.open = 1; };
      ch.onclose = function () { r.open = 0; };
    }
    pc.onicecandidate = function (e) { if (!e.candidate && pc.localDescription) r.sig = btoa(JSON.stringify(pc.localDescription)); };
    pc.onconnectionstatechange = function () { if (pc.connectionState === 'failed' || pc.connectionState === 'closed' || pc.connectionState === 'disconnected') r.open = 0; };
    if (r.host) {
      r.fast = pc.createDataChannel('fast', { ordered: false, maxRetransmits: 0 });
      r.rel = pc.createDataChannel('rel');
      wire(r.fast); wire(r.rel);
      pc.createOffer().then(function (o) { return pc.setLocalDescription(o); });
    } else {
      pc.ondatachannel = function (e) { if (e.channel.label === 'fast') r.fast = e.channel; else r.rel = e.channel; wire(e.channel); };
    }
  },
  RtcSignal: function (ptr) {
    var r = window.__rtc;
    if (!r || !r.pc) return;
    var pc = r.pc, d;
    try { d = JSON.parse(atob(UTF8ToString(ptr))); } catch (e) { return; }
    if (d.type === 'offer' && !r.host && !pc.remoteDescription) {
      pc.setRemoteDescription(d).then(function () { return pc.createAnswer(); }).then(function (a) { return pc.setLocalDescription(a); });
    } else if (d.type === 'answer' && r.host && !pc.remoteDescription) {
      pc.setRemoteDescription(d);
    }
  },
  RtcTakeSignal: function () {
    var r = window.__rtc;
    if (!r || !r.sig) return 0;
    var s = r.sig; r.sig = null;
    var n = lengthBytesUTF8(s) + 1, b = _malloc(n);
    stringToUTF8(s, b, n);
    return b;
  },
  RtcOpen: function () { var r = window.__rtc; return r && r.open ? 1 : 0; },
  RtcSend: function (ptr, reliable) {
    var r = window.__rtc;
    if (!r || !r.open) return 0;
    var ch = reliable ? r.rel : r.fast;
    if (!ch || ch.readyState !== 'open') return 0;
    try { ch.send(UTF8ToString(ptr)); return 1; } catch (e) { return 0; }
  },
  RtcPoll: function () {
    var r = window.__rtc;
    if (!r || !r.q.length) return 0;
    var s = r.q.shift();
    var n = lengthBytesUTF8(s) + 1, b = _malloc(n);
    stringToUTF8(s, b, n);
    return b;
  }
};
mergeInto(LibraryManager.library, WebRtcLib);

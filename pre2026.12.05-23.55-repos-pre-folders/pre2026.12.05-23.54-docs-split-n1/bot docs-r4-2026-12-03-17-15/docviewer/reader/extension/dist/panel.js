"use strict";
(() => {
  var __create = Object.create;
  var __defProp = Object.defineProperty;
  var __getOwnPropDesc = Object.getOwnPropertyDescriptor;
  var __getOwnPropNames = Object.getOwnPropertyNames;
  var __getProtoOf = Object.getPrototypeOf;
  var __hasOwnProp = Object.prototype.hasOwnProperty;
  var __require = /* @__PURE__ */ ((x) => typeof require !== "undefined" ? require : typeof Proxy !== "undefined" ? new Proxy(x, {
    get: (a, b) => (typeof require !== "undefined" ? require : a)[b]
  }) : x)(function(x) {
    if (typeof require !== "undefined") return require.apply(this, arguments);
    throw Error('Dynamic require of "' + x + '" is not supported');
  });
  var __commonJS = (cb, mod) => function __require2() {
    return mod || (0, cb[__getOwnPropNames(cb)[0]])((mod = { exports: {} }).exports, mod), mod.exports;
  };
  var __copyProps = (to, from, except, desc) => {
    if (from && typeof from === "object" || typeof from === "function") {
      for (let key of __getOwnPropNames(from))
        if (!__hasOwnProp.call(to, key) && key !== except)
          __defProp(to, key, { get: () => from[key], enumerable: !(desc = __getOwnPropDesc(from, key)) || desc.enumerable });
    }
    return to;
  };
  var __toESM = (mod, isNodeMode, target) => (target = mod != null ? __create(__getProtoOf(mod)) : {}, __copyProps(
    // If the importer is in node compatibility mode or this is not an ESM
    // file that has been converted to a CommonJS file using a Babel-
    // compatible transform (i.e. "__esModule" has not been set), then set
    // "default" to the CommonJS "module.exports" for node compatibility.
    isNodeMode || !mod || !mod.__esModule ? __defProp(target, "default", { value: mod, enumerable: true }) : target,
    mod
  ));

  // node_modules/web-tree-sitter/tree-sitter.js
  var require_tree_sitter = __commonJS({
    "node_modules/web-tree-sitter/tree-sitter.js"(exports, module) {
      var Module = void 0 !== Module ? Module : {};
      var TreeSitter = function() {
        var initPromise, document = "object" == typeof window ? { currentScript: window.document.currentScript } : null;
        class Parser {
          constructor() {
            this.initialize();
          }
          initialize() {
            throw new Error("cannot construct a Parser before calling `init()`");
          }
          static init(moduleOptions) {
            return initPromise || (Module = Object.assign({}, Module, moduleOptions), initPromise = new Promise((resolveInitPromise) => {
              var moduleOverrides = Object.assign({}, Module), arguments_ = [], thisProgram = "./this.program", quit_ = (e, t) => {
                throw t;
              }, ENVIRONMENT_IS_WEB = "object" == typeof window, ENVIRONMENT_IS_WORKER = "function" == typeof importScripts, ENVIRONMENT_IS_NODE = "object" == typeof process && "object" == typeof process.versions && "string" == typeof process.versions.node, scriptDirectory = "", read_, readAsync, readBinary;
              function locateFile(e) {
                return Module.locateFile ? Module.locateFile(e, scriptDirectory) : scriptDirectory + e;
              }
              if (ENVIRONMENT_IS_NODE) {
                var fs = __require("fs"), nodePath = __require("path");
                scriptDirectory = ENVIRONMENT_IS_WORKER ? nodePath.dirname(scriptDirectory) + "/" : __dirname + "/", read_ = (e, t) => (e = isFileURI(e) ? new URL(e) : nodePath.normalize(e), fs.readFileSync(e, t ? void 0 : "utf8")), readBinary = (e) => {
                  var t = read_(e, true);
                  return t.buffer || (t = new Uint8Array(t)), t;
                }, readAsync = (e, t, _, s = true) => {
                  e = isFileURI(e) ? new URL(e) : nodePath.normalize(e), fs.readFile(e, s ? void 0 : "utf8", (e2, r) => {
                    e2 ? _(e2) : t(s ? r.buffer : r);
                  });
                }, !Module.thisProgram && process.argv.length > 1 && (thisProgram = process.argv[1].replace(/\\/g, "/")), arguments_ = process.argv.slice(2), "undefined" != typeof module && (module.exports = Module), quit_ = (e, t) => {
                  throw process.exitCode = e, t;
                };
              } else (ENVIRONMENT_IS_WEB || ENVIRONMENT_IS_WORKER) && (ENVIRONMENT_IS_WORKER ? scriptDirectory = self.location.href : void 0 !== document && document.currentScript && (scriptDirectory = document.currentScript.src), scriptDirectory = scriptDirectory.startsWith("blob:") ? "" : scriptDirectory.substr(0, scriptDirectory.replace(/[?#].*/, "").lastIndexOf("/") + 1), read_ = (e) => {
                var t = new XMLHttpRequest();
                return t.open("GET", e, false), t.send(null), t.responseText;
              }, ENVIRONMENT_IS_WORKER && (readBinary = (e) => {
                var t = new XMLHttpRequest();
                return t.open("GET", e, false), t.responseType = "arraybuffer", t.send(null), new Uint8Array(t.response);
              }), readAsync = (e, t, _) => {
                var s = new XMLHttpRequest();
                s.open("GET", e, true), s.responseType = "arraybuffer", s.onload = () => {
                  200 == s.status || 0 == s.status && s.response ? t(s.response) : _();
                }, s.onerror = _, s.send(null);
              });
              var out = Module.print || console.log.bind(console), err = Module.printErr || console.error.bind(console);
              Object.assign(Module, moduleOverrides), moduleOverrides = null, Module.arguments && (arguments_ = Module.arguments), Module.thisProgram && (thisProgram = Module.thisProgram), Module.quit && (quit_ = Module.quit);
              var dynamicLibraries = Module.dynamicLibraries || [], wasmBinary, wasmMemory;
              Module.wasmBinary && (wasmBinary = Module.wasmBinary), "object" != typeof WebAssembly && abort("no native wasm support detected");
              var ABORT = false, EXITSTATUS, HEAP8, HEAPU8, HEAP16, HEAPU16, HEAP32, HEAPU32, HEAPF32, HEAPF64;
              function updateMemoryViews() {
                var e = wasmMemory.buffer;
                Module.HEAP8 = HEAP8 = new Int8Array(e), Module.HEAP16 = HEAP16 = new Int16Array(e), Module.HEAPU8 = HEAPU8 = new Uint8Array(e), Module.HEAPU16 = HEAPU16 = new Uint16Array(e), Module.HEAP32 = HEAP32 = new Int32Array(e), Module.HEAPU32 = HEAPU32 = new Uint32Array(e), Module.HEAPF32 = HEAPF32 = new Float32Array(e), Module.HEAPF64 = HEAPF64 = new Float64Array(e);
              }
              var INITIAL_MEMORY = Module.INITIAL_MEMORY || 33554432;
              wasmMemory = Module.wasmMemory ? Module.wasmMemory : new WebAssembly.Memory({ initial: INITIAL_MEMORY / 65536, maximum: 32768 }), updateMemoryViews(), INITIAL_MEMORY = wasmMemory.buffer.byteLength;
              var __ATPRERUN__ = [], __ATINIT__ = [], __ATMAIN__ = [], __ATPOSTRUN__ = [], __RELOC_FUNCS__ = [], runtimeInitialized = false;
              function preRun() {
                if (Module.preRun) for ("function" == typeof Module.preRun && (Module.preRun = [Module.preRun]); Module.preRun.length; ) addOnPreRun(Module.preRun.shift());
                callRuntimeCallbacks(__ATPRERUN__);
              }
              function initRuntime() {
                runtimeInitialized = true, callRuntimeCallbacks(__RELOC_FUNCS__), callRuntimeCallbacks(__ATINIT__);
              }
              function preMain() {
                callRuntimeCallbacks(__ATMAIN__);
              }
              function postRun() {
                if (Module.postRun) for ("function" == typeof Module.postRun && (Module.postRun = [Module.postRun]); Module.postRun.length; ) addOnPostRun(Module.postRun.shift());
                callRuntimeCallbacks(__ATPOSTRUN__);
              }
              function addOnPreRun(e) {
                __ATPRERUN__.unshift(e);
              }
              function addOnInit(e) {
                __ATINIT__.unshift(e);
              }
              function addOnPostRun(e) {
                __ATPOSTRUN__.unshift(e);
              }
              var runDependencies = 0, runDependencyWatcher = null, dependenciesFulfilled = null;
              function getUniqueRunDependency(e) {
                return e;
              }
              function addRunDependency(e) {
                runDependencies++, Module.monitorRunDependencies?.(runDependencies);
              }
              function removeRunDependency(e) {
                if (runDependencies--, Module.monitorRunDependencies?.(runDependencies), 0 == runDependencies && (null !== runDependencyWatcher && (clearInterval(runDependencyWatcher), runDependencyWatcher = null), dependenciesFulfilled)) {
                  var t = dependenciesFulfilled;
                  dependenciesFulfilled = null, t();
                }
              }
              function abort(e) {
                throw Module.onAbort?.(e), err(e = "Aborted(" + e + ")"), ABORT = true, EXITSTATUS = 1, e += ". Build with -sASSERTIONS for more info.", new WebAssembly.RuntimeError(e);
              }
              var dataURIPrefix = "data:application/octet-stream;base64,", isDataURI = (e) => e.startsWith(dataURIPrefix), isFileURI = (e) => e.startsWith("file://"), wasmBinaryFile;
              function getBinarySync(e) {
                if (e == wasmBinaryFile && wasmBinary) return new Uint8Array(wasmBinary);
                if (readBinary) return readBinary(e);
                throw "both async and sync fetching of the wasm failed";
              }
              function getBinaryPromise(e) {
                if (!wasmBinary && (ENVIRONMENT_IS_WEB || ENVIRONMENT_IS_WORKER)) {
                  if ("function" == typeof fetch && !isFileURI(e)) return fetch(e, { credentials: "same-origin" }).then((t) => {
                    if (!t.ok) throw `failed to load wasm binary file at '${e}'`;
                    return t.arrayBuffer();
                  }).catch(() => getBinarySync(e));
                  if (readAsync) return new Promise((t, _) => {
                    readAsync(e, (e2) => t(new Uint8Array(e2)), _);
                  });
                }
                return Promise.resolve().then(() => getBinarySync(e));
              }
              function instantiateArrayBuffer(e, t, _) {
                return getBinaryPromise(e).then((e2) => WebAssembly.instantiate(e2, t)).then(_, (e2) => {
                  err(`failed to asynchronously prepare wasm: ${e2}`), abort(e2);
                });
              }
              function instantiateAsync(e, t, _, s) {
                return e || "function" != typeof WebAssembly.instantiateStreaming || isDataURI(t) || isFileURI(t) || ENVIRONMENT_IS_NODE || "function" != typeof fetch ? instantiateArrayBuffer(t, _, s) : fetch(t, { credentials: "same-origin" }).then((e2) => WebAssembly.instantiateStreaming(e2, _).then(s, function(e3) {
                  return err(`wasm streaming compile failed: ${e3}`), err("falling back to ArrayBuffer instantiation"), instantiateArrayBuffer(t, _, s);
                }));
              }
              function createWasm() {
                var e = { env: wasmImports, wasi_snapshot_preview1: wasmImports, "GOT.mem": new Proxy(wasmImports, GOTHandler), "GOT.func": new Proxy(wasmImports, GOTHandler) };
                function t(e2, t2) {
                  wasmExports = e2.exports, wasmExports = relocateExports(wasmExports, 1024);
                  var _ = getDylinkMetadata(t2);
                  return _.neededDynlibs && (dynamicLibraries = _.neededDynlibs.concat(dynamicLibraries)), mergeLibSymbols(wasmExports, "main"), LDSO.init(), loadDylibs(), addOnInit(wasmExports.__wasm_call_ctors), __RELOC_FUNCS__.push(wasmExports.__wasm_apply_data_relocs), removeRunDependency("wasm-instantiate"), wasmExports;
                }
                if (addRunDependency("wasm-instantiate"), Module.instantiateWasm) try {
                  return Module.instantiateWasm(e, t);
                } catch (e2) {
                  return err(`Module.instantiateWasm callback failed with error: ${e2}`), false;
                }
                return instantiateAsync(wasmBinary, wasmBinaryFile, e, function(e2) {
                  t(e2.instance, e2.module);
                }), {};
              }
              wasmBinaryFile = "tree-sitter.wasm", isDataURI(wasmBinaryFile) || (wasmBinaryFile = locateFile(wasmBinaryFile));
              var ASM_CONSTS = {};
              function ExitStatus(e) {
                this.name = "ExitStatus", this.message = `Program terminated with exit(${e})`, this.status = e;
              }
              var GOT = {}, currentModuleWeakSymbols = /* @__PURE__ */ new Set([]), GOTHandler = { get(e, t) {
                var _ = GOT[t];
                return _ || (_ = GOT[t] = new WebAssembly.Global({ value: "i32", mutable: true })), currentModuleWeakSymbols.has(t) || (_.required = true), _;
              } }, callRuntimeCallbacks = (e) => {
                for (; e.length > 0; ) e.shift()(Module);
              }, UTF8Decoder = "undefined" != typeof TextDecoder ? new TextDecoder("utf8") : void 0, UTF8ArrayToString = (e, t, _) => {
                for (var s = t + _, r = t; e[r] && !(r >= s); ) ++r;
                if (r - t > 16 && e.buffer && UTF8Decoder) return UTF8Decoder.decode(e.subarray(t, r));
                for (var a = ""; t < r; ) {
                  var o = e[t++];
                  if (128 & o) {
                    var n = 63 & e[t++];
                    if (192 != (224 & o)) {
                      var l = 63 & e[t++];
                      if ((o = 224 == (240 & o) ? (15 & o) << 12 | n << 6 | l : (7 & o) << 18 | n << 12 | l << 6 | 63 & e[t++]) < 65536) a += String.fromCharCode(o);
                      else {
                        var d = o - 65536;
                        a += String.fromCharCode(55296 | d >> 10, 56320 | 1023 & d);
                      }
                    } else a += String.fromCharCode((31 & o) << 6 | n);
                  } else a += String.fromCharCode(o);
                }
                return a;
              }, getDylinkMetadata = (e) => {
                var t = 0, _ = 0;
                function s() {
                  for (var _2 = 0, s2 = 1; ; ) {
                    var r2 = e[t++];
                    if (_2 += (127 & r2) * s2, s2 *= 128, !(128 & r2)) break;
                  }
                  return _2;
                }
                function r() {
                  var _2 = s();
                  return UTF8ArrayToString(e, (t += _2) - _2, _2);
                }
                function a(e2, t2) {
                  if (e2) throw new Error(t2);
                }
                var o = "dylink.0";
                if (e instanceof WebAssembly.Module) {
                  var n = WebAssembly.Module.customSections(e, o);
                  0 === n.length && (o = "dylink", n = WebAssembly.Module.customSections(e, o)), a(0 === n.length, "need dylink section"), _ = (e = new Uint8Array(n[0])).length;
                } else {
                  a(!(1836278016 == new Uint32Array(new Uint8Array(e.subarray(0, 24)).buffer)[0]), "need to see wasm magic number"), a(0 !== e[8], "need the dylink section to be first"), t = 9;
                  var l = s();
                  _ = t + l, o = r();
                }
                var d = { neededDynlibs: [], tlsExports: /* @__PURE__ */ new Set(), weakImports: /* @__PURE__ */ new Set() };
                if ("dylink" == o) {
                  d.memorySize = s(), d.memoryAlign = s(), d.tableSize = s(), d.tableAlign = s();
                  for (var u = s(), m = 0; m < u; ++m) {
                    var c = r();
                    d.neededDynlibs.push(c);
                  }
                } else {
                  a("dylink.0" !== o);
                  for (; t < _; ) {
                    var w = e[t++], p = s();
                    if (1 === w) d.memorySize = s(), d.memoryAlign = s(), d.tableSize = s(), d.tableAlign = s();
                    else if (2 === w) for (u = s(), m = 0; m < u; ++m) c = r(), d.neededDynlibs.push(c);
                    else if (3 === w) for (var h = s(); h--; ) {
                      var g = r();
                      256 & s() && d.tlsExports.add(g);
                    }
                    else if (4 === w) for (h = s(); h--; ) {
                      r(), g = r();
                      1 == (3 & s()) && d.weakImports.add(g);
                    }
                    else t += p;
                  }
                }
                return d;
              };
              function getValue(e, t = "i8") {
                switch (t.endsWith("*") && (t = "*"), t) {
                  case "i1":
                  case "i8":
                    return HEAP8[e];
                  case "i16":
                    return HEAP16[e >> 1];
                  case "i32":
                    return HEAP32[e >> 2];
                  case "i64":
                    abort("to do getValue(i64) use WASM_BIGINT");
                  case "float":
                    return HEAPF32[e >> 2];
                  case "double":
                    return HEAPF64[e >> 3];
                  case "*":
                    return HEAPU32[e >> 2];
                  default:
                    abort(`invalid type for getValue: ${t}`);
                }
              }
              var newDSO = (e, t, _) => {
                var s = { refcount: 1 / 0, name: e, exports: _, global: true };
                return LDSO.loadedLibsByName[e] = s, null != t && (LDSO.loadedLibsByHandle[t] = s), s;
              }, LDSO = { loadedLibsByName: {}, loadedLibsByHandle: {}, init() {
                newDSO("__main__", 0, wasmImports);
              } }, ___heap_base = 78096, zeroMemory = (e, t) => (HEAPU8.fill(0, e, e + t), e), alignMemory = (e, t) => Math.ceil(e / t) * t, getMemory = (e) => {
                if (runtimeInitialized) return zeroMemory(_malloc(e), e);
                var t = ___heap_base, _ = t + alignMemory(e, 16);
                return ___heap_base = _, GOT.__heap_base.value = _, t;
              }, isInternalSym = (e) => ["__cpp_exception", "__c_longjmp", "__wasm_apply_data_relocs", "__dso_handle", "__tls_size", "__tls_align", "__set_stack_limits", "_emscripten_tls_init", "__wasm_init_tls", "__wasm_call_ctors", "__start_em_asm", "__stop_em_asm", "__start_em_js", "__stop_em_js"].includes(e) || e.startsWith("__em_js__"), uleb128Encode = (e, t) => {
                e < 128 ? t.push(e) : t.push(e % 128 | 128, e >> 7);
              }, sigToWasmTypes = (e) => {
                for (var t = { i: "i32", j: "i64", f: "f32", d: "f64", e: "externref", p: "i32" }, _ = { parameters: [], results: "v" == e[0] ? [] : [t[e[0]]] }, s = 1; s < e.length; ++s) _.parameters.push(t[e[s]]);
                return _;
              }, generateFuncType = (e, t) => {
                var _ = e.slice(0, 1), s = e.slice(1), r = { i: 127, p: 127, j: 126, f: 125, d: 124, e: 111 };
                t.push(96), uleb128Encode(s.length, t);
                for (var a = 0; a < s.length; ++a) t.push(r[s[a]]);
                "v" == _ ? t.push(0) : t.push(1, r[_]);
              }, convertJsFunctionToWasm = (e, t) => {
                if ("function" == typeof WebAssembly.Function) return new WebAssembly.Function(sigToWasmTypes(t), e);
                var _ = [1];
                generateFuncType(t, _);
                var s = [0, 97, 115, 109, 1, 0, 0, 0, 1];
                uleb128Encode(_.length, s), s.push(..._), s.push(2, 7, 1, 1, 101, 1, 102, 0, 0, 7, 5, 1, 1, 102, 0, 0);
                var r = new WebAssembly.Module(new Uint8Array(s));
                return new WebAssembly.Instance(r, { e: { f: e } }).exports.f;
              }, wasmTableMirror = [], wasmTable = new WebAssembly.Table({ initial: 27, element: "anyfunc" }), getWasmTableEntry = (e) => {
                var t = wasmTableMirror[e];
                return t || (e >= wasmTableMirror.length && (wasmTableMirror.length = e + 1), wasmTableMirror[e] = t = wasmTable.get(e)), t;
              }, updateTableMap = (e, t) => {
                if (functionsInTableMap) for (var _ = e; _ < e + t; _++) {
                  var s = getWasmTableEntry(_);
                  s && functionsInTableMap.set(s, _);
                }
              }, functionsInTableMap, getFunctionAddress = (e) => (functionsInTableMap || (functionsInTableMap = /* @__PURE__ */ new WeakMap(), updateTableMap(0, wasmTable.length)), functionsInTableMap.get(e) || 0), freeTableIndexes = [], getEmptyTableSlot = () => {
                if (freeTableIndexes.length) return freeTableIndexes.pop();
                try {
                  wasmTable.grow(1);
                } catch (e) {
                  if (!(e instanceof RangeError)) throw e;
                  throw "Unable to grow wasm table. Set ALLOW_TABLE_GROWTH.";
                }
                return wasmTable.length - 1;
              }, setWasmTableEntry = (e, t) => {
                wasmTable.set(e, t), wasmTableMirror[e] = wasmTable.get(e);
              }, addFunction = (e, t) => {
                var _ = getFunctionAddress(e);
                if (_) return _;
                var s = getEmptyTableSlot();
                try {
                  setWasmTableEntry(s, e);
                } catch (_2) {
                  if (!(_2 instanceof TypeError)) throw _2;
                  var r = convertJsFunctionToWasm(e, t);
                  setWasmTableEntry(s, r);
                }
                return functionsInTableMap.set(e, s), s;
              }, updateGOT = (e, t) => {
                for (var _ in e) if (!isInternalSym(_)) {
                  var s = e[_];
                  _.startsWith("orig$") && (_ = _.split("$")[1], t = true), GOT[_] ||= new WebAssembly.Global({ value: "i32", mutable: true }), (t || 0 == GOT[_].value) && ("function" == typeof s ? GOT[_].value = addFunction(s) : "number" == typeof s ? GOT[_].value = s : err(`unhandled export type for '${_}': ${typeof s}`));
                }
              }, relocateExports = (e, t, _) => {
                var s = {};
                for (var r in e) {
                  var a = e[r];
                  "object" == typeof a && (a = a.value), "number" == typeof a && (a += t), s[r] = a;
                }
                return updateGOT(s, _), s;
              }, isSymbolDefined = (e) => {
                var t = wasmImports[e];
                return !(!t || t.stub);
              }, dynCallLegacy = (e, t, _) => (0, Module["dynCall_" + e])(t, ..._), dynCall = (e, t, _ = []) => e.includes("j") ? dynCallLegacy(e, t, _) : getWasmTableEntry(t)(..._), createInvokeFunction = (e) => function() {
                var t = stackSave();
                try {
                  return dynCall(e, arguments[0], Array.prototype.slice.call(arguments, 1));
                } catch (e2) {
                  if (stackRestore(t), e2 !== e2 + 0) throw e2;
                  _setThrew(1, 0);
                }
              }, resolveGlobalSymbol = (e, t = false) => {
                var _;
                return t && "orig$" + e in wasmImports && (e = "orig$" + e), isSymbolDefined(e) ? _ = wasmImports[e] : e.startsWith("invoke_") && (_ = wasmImports[e] = createInvokeFunction(e.split("_")[1])), { sym: _, name: e };
              }, UTF8ToString = (e, t) => e ? UTF8ArrayToString(HEAPU8, e, t) : "", loadWebAssemblyModule = (binary, flags, libName, localScope, handle) => {
                var metadata = getDylinkMetadata(binary);
                function loadModule() {
                  var firstLoad = !handle || !HEAP8[handle + 8];
                  if (firstLoad) {
                    var memAlign = Math.pow(2, metadata.memoryAlign), memoryBase = metadata.memorySize ? alignMemory(getMemory(metadata.memorySize + memAlign), memAlign) : 0, tableBase = metadata.tableSize ? wasmTable.length : 0;
                    handle && (HEAP8[handle + 8] = 1, HEAPU32[handle + 12 >> 2] = memoryBase, HEAP32[handle + 16 >> 2] = metadata.memorySize, HEAPU32[handle + 20 >> 2] = tableBase, HEAP32[handle + 24 >> 2] = metadata.tableSize);
                  } else memoryBase = HEAPU32[handle + 12 >> 2], tableBase = HEAPU32[handle + 20 >> 2];
                  var tableGrowthNeeded = tableBase + metadata.tableSize - wasmTable.length, moduleExports;
                  function resolveSymbol(e) {
                    var t = resolveGlobalSymbol(e).sym;
                    return !t && localScope && (t = localScope[e]), t || (t = moduleExports[e]), t;
                  }
                  tableGrowthNeeded > 0 && wasmTable.grow(tableGrowthNeeded);
                  var proxyHandler = { get(e, t) {
                    switch (t) {
                      case "__memory_base":
                        return memoryBase;
                      case "__table_base":
                        return tableBase;
                    }
                    if (t in wasmImports && !wasmImports[t].stub) return wasmImports[t];
                    var _;
                    t in e || (e[t] = (...e2) => (_ ||= resolveSymbol(t), _(...e2)));
                    return e[t];
                  } }, proxy = new Proxy({}, proxyHandler), info = { "GOT.mem": new Proxy({}, GOTHandler), "GOT.func": new Proxy({}, GOTHandler), env: proxy, wasi_snapshot_preview1: proxy };
                  function postInstantiation(module, instance) {
                    function addEmAsm(addr, body) {
                      for (var args = [], arity = 0; arity < 16 && -1 != body.indexOf("$" + arity); arity++) args.push("$" + arity);
                      args = args.join(",");
                      var func = `(${args}) => { ${body} };`;
                      ASM_CONSTS[start] = eval(func);
                    }
                    if (updateTableMap(tableBase, metadata.tableSize), moduleExports = relocateExports(instance.exports, memoryBase), flags.allowUndefined || reportUndefinedSymbols(), "__start_em_asm" in moduleExports) for (var start = moduleExports.__start_em_asm, stop = moduleExports.__stop_em_asm; start < stop; ) {
                      var jsString = UTF8ToString(start);
                      addEmAsm(start, jsString), start = HEAPU8.indexOf(0, start) + 1;
                    }
                    function addEmJs(name, cSig, body) {
                      var jsArgs = [];
                      if (cSig = cSig.slice(1, -1), "void" != cSig) for (var i in cSig = cSig.split(","), cSig) {
                        var jsArg = cSig[i].split(" ").pop();
                        jsArgs.push(jsArg.replace("*", ""));
                      }
                      var func = `(${jsArgs}) => ${body};`;
                      moduleExports[name] = eval(func);
                    }
                    for (var name in moduleExports) if (name.startsWith("__em_js__")) {
                      var start = moduleExports[name], jsString = UTF8ToString(start), parts = jsString.split("<::>");
                      addEmJs(name.replace("__em_js__", ""), parts[0], parts[1]), delete moduleExports[name];
                    }
                    var applyRelocs = moduleExports.__wasm_apply_data_relocs;
                    applyRelocs && (runtimeInitialized ? applyRelocs() : __RELOC_FUNCS__.push(applyRelocs));
                    var init = moduleExports.__wasm_call_ctors;
                    return init && (runtimeInitialized ? init() : __ATINIT__.push(init)), moduleExports;
                  }
                  if (flags.loadAsync) {
                    if (binary instanceof WebAssembly.Module) {
                      var instance = new WebAssembly.Instance(binary, info);
                      return Promise.resolve(postInstantiation(binary, instance));
                    }
                    return WebAssembly.instantiate(binary, info).then((e) => postInstantiation(e.module, e.instance));
                  }
                  var module = binary instanceof WebAssembly.Module ? binary : new WebAssembly.Module(binary), instance = new WebAssembly.Instance(module, info);
                  return postInstantiation(module, instance);
                }
                return currentModuleWeakSymbols = metadata.weakImports, flags.loadAsync ? metadata.neededDynlibs.reduce((e, t) => e.then(() => loadDynamicLibrary(t, flags)), Promise.resolve()).then(loadModule) : (metadata.neededDynlibs.forEach((e) => loadDynamicLibrary(e, flags, localScope)), loadModule());
              }, mergeLibSymbols = (e, t) => {
                for (var [_, s] of Object.entries(e)) {
                  const e2 = (e3) => {
                    isSymbolDefined(e3) || (wasmImports[e3] = s);
                  };
                  e2(_);
                  const t2 = "__main_argc_argv";
                  "main" == _ && e2(t2), _ == t2 && e2("main"), _.startsWith("dynCall_") && !Module.hasOwnProperty(_) && (Module[_] = s);
                }
              }, asyncLoad = (e, t, _, s) => {
                var r = s ? "" : getUniqueRunDependency(`al ${e}`);
                readAsync(e, (e2) => {
                  t(new Uint8Array(e2)), r && removeRunDependency(r);
                }, (t2) => {
                  if (!_) throw `Loading data file "${e}" failed.`;
                  _();
                }), r && addRunDependency(r);
              };
              function loadDynamicLibrary(e, t = { global: true, nodelete: true }, _, s) {
                var r = LDSO.loadedLibsByName[e];
                if (r) return t.global ? r.global || (r.global = true, mergeLibSymbols(r.exports, e)) : _ && Object.assign(_, r.exports), t.nodelete && r.refcount !== 1 / 0 && (r.refcount = 1 / 0), r.refcount++, s && (LDSO.loadedLibsByHandle[s] = r), !t.loadAsync || Promise.resolve(true);
                function a() {
                  if (s) {
                    var _2 = HEAPU32[s + 28 >> 2], r2 = HEAPU32[s + 32 >> 2];
                    if (_2 && r2) {
                      var a2 = HEAP8.slice(_2, _2 + r2);
                      return t.loadAsync ? Promise.resolve(a2) : a2;
                    }
                  }
                  var o2 = locateFile(e);
                  if (t.loadAsync) return new Promise(function(e2, t2) {
                    asyncLoad(o2, e2, t2);
                  });
                  if (!readBinary) throw new Error(`${o2}: file not found, and synchronous loading of external files is not available`);
                  return readBinary(o2);
                }
                function o() {
                  return t.loadAsync ? a().then((r2) => loadWebAssemblyModule(r2, t, e, _, s)) : loadWebAssemblyModule(a(), t, e, _, s);
                }
                function n(t2) {
                  r.global ? mergeLibSymbols(t2, e) : _ && Object.assign(_, t2), r.exports = t2;
                }
                return (r = newDSO(e, s, "loading")).refcount = t.nodelete ? 1 / 0 : 1, r.global = t.global, t.loadAsync ? o().then((e2) => (n(e2), true)) : (n(o()), true);
              }
              var reportUndefinedSymbols = () => {
                for (var [e, t] of Object.entries(GOT)) if (0 == t.value) {
                  var _ = resolveGlobalSymbol(e, true).sym;
                  if (!_ && !t.required) continue;
                  if ("function" == typeof _) t.value = addFunction(_, _.sig);
                  else {
                    if ("number" != typeof _) throw new Error(`bad export type for '${e}': ${typeof _}`);
                    t.value = _;
                  }
                }
              }, loadDylibs = () => {
                dynamicLibraries.length ? (addRunDependency("loadDylibs"), dynamicLibraries.reduce((e, t) => e.then(() => loadDynamicLibrary(t, { loadAsync: true, global: true, nodelete: true, allowUndefined: true })), Promise.resolve()).then(() => {
                  reportUndefinedSymbols(), removeRunDependency("loadDylibs");
                })) : reportUndefinedSymbols();
              }, noExitRuntime = Module.noExitRuntime || true;
              function setValue(e, t, _ = "i8") {
                switch (_.endsWith("*") && (_ = "*"), _) {
                  case "i1":
                  case "i8":
                    HEAP8[e] = t;
                    break;
                  case "i16":
                    HEAP16[e >> 1] = t;
                    break;
                  case "i32":
                    HEAP32[e >> 2] = t;
                    break;
                  case "i64":
                    abort("to do setValue(i64) use WASM_BIGINT");
                  case "float":
                    HEAPF32[e >> 2] = t;
                    break;
                  case "double":
                    HEAPF64[e >> 3] = t;
                    break;
                  case "*":
                    HEAPU32[e >> 2] = t;
                    break;
                  default:
                    abort(`invalid type for setValue: ${_}`);
                }
              }
              var ___memory_base = new WebAssembly.Global({ value: "i32", mutable: false }, 1024), ___stack_pointer = new WebAssembly.Global({ value: "i32", mutable: true }, 78096), ___table_base = new WebAssembly.Global({ value: "i32", mutable: false }, 1), nowIsMonotonic = 1, __emscripten_get_now_is_monotonic = () => nowIsMonotonic;
              __emscripten_get_now_is_monotonic.sig = "i";
              var _abort = () => {
                abort("");
              };
              _abort.sig = "v";
              var _emscripten_date_now = () => Date.now(), _emscripten_get_now;
              _emscripten_date_now.sig = "d", _emscripten_get_now = () => performance.now(), _emscripten_get_now.sig = "d";
              var _emscripten_memcpy_js = (e, t, _) => HEAPU8.copyWithin(e, t, t + _);
              _emscripten_memcpy_js.sig = "vppp";
              var getHeapMax = () => 2147483648, growMemory = (e) => {
                var t = (e - wasmMemory.buffer.byteLength + 65535) / 65536;
                try {
                  return wasmMemory.grow(t), updateMemoryViews(), 1;
                } catch (e2) {
                }
              }, _emscripten_resize_heap = (e) => {
                var t = HEAPU8.length;
                e >>>= 0;
                var _ = getHeapMax();
                if (e > _) return false;
                for (var s, r, a = 1; a <= 4; a *= 2) {
                  var o = t * (1 + 0.2 / a);
                  o = Math.min(o, e + 100663296);
                  var n = Math.min(_, (s = Math.max(e, o)) + ((r = 65536) - s % r) % r);
                  if (growMemory(n)) return true;
                }
                return false;
              };
              _emscripten_resize_heap.sig = "ip";
              var _fd_close = (e) => 52;
              _fd_close.sig = "ii";
              var convertI32PairToI53Checked = (e, t) => t + 2097152 >>> 0 < 4194305 - !!e ? (e >>> 0) + 4294967296 * t : NaN;
              function _fd_seek(e, t, _, s, r) {
                convertI32PairToI53Checked(t, _);
                return 70;
              }
              _fd_seek.sig = "iiiiip";
              var printCharBuffers = [null, [], []], printChar = (e, t) => {
                var _ = printCharBuffers[e];
                0 === t || 10 === t ? ((1 === e ? out : err)(UTF8ArrayToString(_, 0)), _.length = 0) : _.push(t);
              }, SYSCALLS = { varargs: void 0, get() {
                var e = HEAP32[+SYSCALLS.varargs >> 2];
                return SYSCALLS.varargs += 4, e;
              }, getp: () => SYSCALLS.get(), getStr: (e) => UTF8ToString(e) }, _fd_write = (e, t, _, s) => {
                for (var r = 0, a = 0; a < _; a++) {
                  var o = HEAPU32[t >> 2], n = HEAPU32[t + 4 >> 2];
                  t += 8;
                  for (var l = 0; l < n; l++) printChar(e, HEAPU8[o + l]);
                  r += n;
                }
                return HEAPU32[s >> 2] = r, 0;
              };
              function _tree_sitter_log_callback(e, t) {
                if (currentLogCallback) {
                  const _ = UTF8ToString(t);
                  currentLogCallback(_, 0 !== e);
                }
              }
              function _tree_sitter_parse_callback(e, t, _, s, r) {
                const a = currentParseCallback(t, { row: _, column: s });
                "string" == typeof a ? (setValue(r, a.length, "i32"), stringToUTF16(a, e, 10240)) : setValue(r, 0, "i32");
              }
              _fd_write.sig = "iippp";
              var runtimeKeepaliveCounter = 0, keepRuntimeAlive = () => noExitRuntime || runtimeKeepaliveCounter > 0, _proc_exit = (e) => {
                EXITSTATUS = e, keepRuntimeAlive() || (Module.onExit?.(e), ABORT = true), quit_(e, new ExitStatus(e));
              };
              _proc_exit.sig = "vi";
              var exitJS = (e, t) => {
                EXITSTATUS = e, _proc_exit(e);
              }, handleException = (e) => {
                if (e instanceof ExitStatus || "unwind" == e) return EXITSTATUS;
                quit_(1, e);
              }, lengthBytesUTF8 = (e) => {
                for (var t = 0, _ = 0; _ < e.length; ++_) {
                  var s = e.charCodeAt(_);
                  s <= 127 ? t++ : s <= 2047 ? t += 2 : s >= 55296 && s <= 57343 ? (t += 4, ++_) : t += 3;
                }
                return t;
              }, stringToUTF8Array = (e, t, _, s) => {
                if (!(s > 0)) return 0;
                for (var r = _, a = _ + s - 1, o = 0; o < e.length; ++o) {
                  var n = e.charCodeAt(o);
                  if (n >= 55296 && n <= 57343) n = 65536 + ((1023 & n) << 10) | 1023 & e.charCodeAt(++o);
                  if (n <= 127) {
                    if (_ >= a) break;
                    t[_++] = n;
                  } else if (n <= 2047) {
                    if (_ + 1 >= a) break;
                    t[_++] = 192 | n >> 6, t[_++] = 128 | 63 & n;
                  } else if (n <= 65535) {
                    if (_ + 2 >= a) break;
                    t[_++] = 224 | n >> 12, t[_++] = 128 | n >> 6 & 63, t[_++] = 128 | 63 & n;
                  } else {
                    if (_ + 3 >= a) break;
                    t[_++] = 240 | n >> 18, t[_++] = 128 | n >> 12 & 63, t[_++] = 128 | n >> 6 & 63, t[_++] = 128 | 63 & n;
                  }
                }
                return t[_] = 0, _ - r;
              }, stringToUTF8 = (e, t, _) => stringToUTF8Array(e, HEAPU8, t, _), stringToUTF8OnStack = (e) => {
                var t = lengthBytesUTF8(e) + 1, _ = stackAlloc(t);
                return stringToUTF8(e, _, t), _;
              }, stringToUTF16 = (e, t, _) => {
                if (_ ??= 2147483647, _ < 2) return 0;
                for (var s = t, r = (_ -= 2) < 2 * e.length ? _ / 2 : e.length, a = 0; a < r; ++a) {
                  var o = e.charCodeAt(a);
                  HEAP16[t >> 1] = o, t += 2;
                }
                return HEAP16[t >> 1] = 0, t - s;
              }, AsciiToString = (e) => {
                for (var t = ""; ; ) {
                  var _ = HEAPU8[e++];
                  if (!_) return t;
                  t += String.fromCharCode(_);
                }
              }, wasmImports = { __heap_base: ___heap_base, __indirect_function_table: wasmTable, __memory_base: ___memory_base, __stack_pointer: ___stack_pointer, __table_base: ___table_base, _emscripten_get_now_is_monotonic: __emscripten_get_now_is_monotonic, abort: _abort, emscripten_get_now: _emscripten_get_now, emscripten_memcpy_js: _emscripten_memcpy_js, emscripten_resize_heap: _emscripten_resize_heap, fd_close: _fd_close, fd_seek: _fd_seek, fd_write: _fd_write, memory: wasmMemory, tree_sitter_log_callback: _tree_sitter_log_callback, tree_sitter_parse_callback: _tree_sitter_parse_callback }, wasmExports = createWasm(), ___wasm_call_ctors = () => (___wasm_call_ctors = wasmExports.__wasm_call_ctors)(), ___wasm_apply_data_relocs = () => (___wasm_apply_data_relocs = wasmExports.__wasm_apply_data_relocs)(), _malloc = Module._malloc = (e) => (_malloc = Module._malloc = wasmExports.malloc)(e), _calloc = Module._calloc = (e, t) => (_calloc = Module._calloc = wasmExports.calloc)(e, t), _realloc = Module._realloc = (e, t) => (_realloc = Module._realloc = wasmExports.realloc)(e, t), _free = Module._free = (e) => (_free = Module._free = wasmExports.free)(e), _ts_language_symbol_count = Module._ts_language_symbol_count = (e) => (_ts_language_symbol_count = Module._ts_language_symbol_count = wasmExports.ts_language_symbol_count)(e), _ts_language_state_count = Module._ts_language_state_count = (e) => (_ts_language_state_count = Module._ts_language_state_count = wasmExports.ts_language_state_count)(e), _ts_language_version = Module._ts_language_version = (e) => (_ts_language_version = Module._ts_language_version = wasmExports.ts_language_version)(e), _ts_language_field_count = Module._ts_language_field_count = (e) => (_ts_language_field_count = Module._ts_language_field_count = wasmExports.ts_language_field_count)(e), _ts_language_next_state = Module._ts_language_next_state = (e, t, _) => (_ts_language_next_state = Module._ts_language_next_state = wasmExports.ts_language_next_state)(e, t, _), _ts_language_symbol_name = Module._ts_language_symbol_name = (e, t) => (_ts_language_symbol_name = Module._ts_language_symbol_name = wasmExports.ts_language_symbol_name)(e, t), _ts_language_symbol_for_name = Module._ts_language_symbol_for_name = (e, t, _, s) => (_ts_language_symbol_for_name = Module._ts_language_symbol_for_name = wasmExports.ts_language_symbol_for_name)(e, t, _, s), _strncmp = Module._strncmp = (e, t, _) => (_strncmp = Module._strncmp = wasmExports.strncmp)(e, t, _), _ts_language_symbol_type = Module._ts_language_symbol_type = (e, t) => (_ts_language_symbol_type = Module._ts_language_symbol_type = wasmExports.ts_language_symbol_type)(e, t), _ts_language_field_name_for_id = Module._ts_language_field_name_for_id = (e, t) => (_ts_language_field_name_for_id = Module._ts_language_field_name_for_id = wasmExports.ts_language_field_name_for_id)(e, t), _ts_lookahead_iterator_new = Module._ts_lookahead_iterator_new = (e, t) => (_ts_lookahead_iterator_new = Module._ts_lookahead_iterator_new = wasmExports.ts_lookahead_iterator_new)(e, t), _ts_lookahead_iterator_delete = Module._ts_lookahead_iterator_delete = (e) => (_ts_lookahead_iterator_delete = Module._ts_lookahead_iterator_delete = wasmExports.ts_lookahead_iterator_delete)(e), _ts_lookahead_iterator_reset_state = Module._ts_lookahead_iterator_reset_state = (e, t) => (_ts_lookahead_iterator_reset_state = Module._ts_lookahead_iterator_reset_state = wasmExports.ts_lookahead_iterator_reset_state)(e, t), _ts_lookahead_iterator_reset = Module._ts_lookahead_iterator_reset = (e, t, _) => (_ts_lookahead_iterator_reset = Module._ts_lookahead_iterator_reset = wasmExports.ts_lookahead_iterator_reset)(e, t, _), _ts_lookahead_iterator_next = Module._ts_lookahead_iterator_next = (e) => (_ts_lookahead_iterator_next = Module._ts_lookahead_iterator_next = wasmExports.ts_lookahead_iterator_next)(e), _ts_lookahead_iterator_current_symbol = Module._ts_lookahead_iterator_current_symbol = (e) => (_ts_lookahead_iterator_current_symbol = Module._ts_lookahead_iterator_current_symbol = wasmExports.ts_lookahead_iterator_current_symbol)(e), _memset = Module._memset = (e, t, _) => (_memset = Module._memset = wasmExports.memset)(e, t, _), _memcpy = Module._memcpy = (e, t, _) => (_memcpy = Module._memcpy = wasmExports.memcpy)(e, t, _), _ts_parser_delete = Module._ts_parser_delete = (e) => (_ts_parser_delete = Module._ts_parser_delete = wasmExports.ts_parser_delete)(e), _ts_parser_reset = Module._ts_parser_reset = (e) => (_ts_parser_reset = Module._ts_parser_reset = wasmExports.ts_parser_reset)(e), _ts_parser_set_language = Module._ts_parser_set_language = (e, t) => (_ts_parser_set_language = Module._ts_parser_set_language = wasmExports.ts_parser_set_language)(e, t), _ts_parser_timeout_micros = Module._ts_parser_timeout_micros = (e) => (_ts_parser_timeout_micros = Module._ts_parser_timeout_micros = wasmExports.ts_parser_timeout_micros)(e), _ts_parser_set_timeout_micros = Module._ts_parser_set_timeout_micros = (e, t, _) => (_ts_parser_set_timeout_micros = Module._ts_parser_set_timeout_micros = wasmExports.ts_parser_set_timeout_micros)(e, t, _), _ts_parser_set_included_ranges = Module._ts_parser_set_included_ranges = (e, t, _) => (_ts_parser_set_included_ranges = Module._ts_parser_set_included_ranges = wasmExports.ts_parser_set_included_ranges)(e, t, _), _memmove = Module._memmove = (e, t, _) => (_memmove = Module._memmove = wasmExports.memmove)(e, t, _), _memcmp = Module._memcmp = (e, t, _) => (_memcmp = Module._memcmp = wasmExports.memcmp)(e, t, _), _ts_query_new = Module._ts_query_new = (e, t, _, s, r) => (_ts_query_new = Module._ts_query_new = wasmExports.ts_query_new)(e, t, _, s, r), _ts_query_delete = Module._ts_query_delete = (e) => (_ts_query_delete = Module._ts_query_delete = wasmExports.ts_query_delete)(e), _iswspace = Module._iswspace = (e) => (_iswspace = Module._iswspace = wasmExports.iswspace)(e), _iswalnum = Module._iswalnum = (e) => (_iswalnum = Module._iswalnum = wasmExports.iswalnum)(e), _ts_query_pattern_count = Module._ts_query_pattern_count = (e) => (_ts_query_pattern_count = Module._ts_query_pattern_count = wasmExports.ts_query_pattern_count)(e), _ts_query_capture_count = Module._ts_query_capture_count = (e) => (_ts_query_capture_count = Module._ts_query_capture_count = wasmExports.ts_query_capture_count)(e), _ts_query_string_count = Module._ts_query_string_count = (e) => (_ts_query_string_count = Module._ts_query_string_count = wasmExports.ts_query_string_count)(e), _ts_query_capture_name_for_id = Module._ts_query_capture_name_for_id = (e, t, _) => (_ts_query_capture_name_for_id = Module._ts_query_capture_name_for_id = wasmExports.ts_query_capture_name_for_id)(e, t, _), _ts_query_string_value_for_id = Module._ts_query_string_value_for_id = (e, t, _) => (_ts_query_string_value_for_id = Module._ts_query_string_value_for_id = wasmExports.ts_query_string_value_for_id)(e, t, _), _ts_query_predicates_for_pattern = Module._ts_query_predicates_for_pattern = (e, t, _) => (_ts_query_predicates_for_pattern = Module._ts_query_predicates_for_pattern = wasmExports.ts_query_predicates_for_pattern)(e, t, _), _ts_query_disable_capture = Module._ts_query_disable_capture = (e, t, _) => (_ts_query_disable_capture = Module._ts_query_disable_capture = wasmExports.ts_query_disable_capture)(e, t, _), _ts_tree_copy = Module._ts_tree_copy = (e) => (_ts_tree_copy = Module._ts_tree_copy = wasmExports.ts_tree_copy)(e), _ts_tree_delete = Module._ts_tree_delete = (e) => (_ts_tree_delete = Module._ts_tree_delete = wasmExports.ts_tree_delete)(e), _ts_init = Module._ts_init = () => (_ts_init = Module._ts_init = wasmExports.ts_init)(), _ts_parser_new_wasm = Module._ts_parser_new_wasm = () => (_ts_parser_new_wasm = Module._ts_parser_new_wasm = wasmExports.ts_parser_new_wasm)(), _ts_parser_enable_logger_wasm = Module._ts_parser_enable_logger_wasm = (e, t) => (_ts_parser_enable_logger_wasm = Module._ts_parser_enable_logger_wasm = wasmExports.ts_parser_enable_logger_wasm)(e, t), _ts_parser_parse_wasm = Module._ts_parser_parse_wasm = (e, t, _, s, r) => (_ts_parser_parse_wasm = Module._ts_parser_parse_wasm = wasmExports.ts_parser_parse_wasm)(e, t, _, s, r), _ts_parser_included_ranges_wasm = Module._ts_parser_included_ranges_wasm = (e) => (_ts_parser_included_ranges_wasm = Module._ts_parser_included_ranges_wasm = wasmExports.ts_parser_included_ranges_wasm)(e), _ts_language_type_is_named_wasm = Module._ts_language_type_is_named_wasm = (e, t) => (_ts_language_type_is_named_wasm = Module._ts_language_type_is_named_wasm = wasmExports.ts_language_type_is_named_wasm)(e, t), _ts_language_type_is_visible_wasm = Module._ts_language_type_is_visible_wasm = (e, t) => (_ts_language_type_is_visible_wasm = Module._ts_language_type_is_visible_wasm = wasmExports.ts_language_type_is_visible_wasm)(e, t), _ts_tree_root_node_wasm = Module._ts_tree_root_node_wasm = (e) => (_ts_tree_root_node_wasm = Module._ts_tree_root_node_wasm = wasmExports.ts_tree_root_node_wasm)(e), _ts_tree_root_node_with_offset_wasm = Module._ts_tree_root_node_with_offset_wasm = (e) => (_ts_tree_root_node_with_offset_wasm = Module._ts_tree_root_node_with_offset_wasm = wasmExports.ts_tree_root_node_with_offset_wasm)(e), _ts_tree_edit_wasm = Module._ts_tree_edit_wasm = (e) => (_ts_tree_edit_wasm = Module._ts_tree_edit_wasm = wasmExports.ts_tree_edit_wasm)(e), _ts_tree_included_ranges_wasm = Module._ts_tree_included_ranges_wasm = (e) => (_ts_tree_included_ranges_wasm = Module._ts_tree_included_ranges_wasm = wasmExports.ts_tree_included_ranges_wasm)(e), _ts_tree_get_changed_ranges_wasm = Module._ts_tree_get_changed_ranges_wasm = (e, t) => (_ts_tree_get_changed_ranges_wasm = Module._ts_tree_get_changed_ranges_wasm = wasmExports.ts_tree_get_changed_ranges_wasm)(e, t), _ts_tree_cursor_new_wasm = Module._ts_tree_cursor_new_wasm = (e) => (_ts_tree_cursor_new_wasm = Module._ts_tree_cursor_new_wasm = wasmExports.ts_tree_cursor_new_wasm)(e), _ts_tree_cursor_delete_wasm = Module._ts_tree_cursor_delete_wasm = (e) => (_ts_tree_cursor_delete_wasm = Module._ts_tree_cursor_delete_wasm = wasmExports.ts_tree_cursor_delete_wasm)(e), _ts_tree_cursor_reset_wasm = Module._ts_tree_cursor_reset_wasm = (e) => (_ts_tree_cursor_reset_wasm = Module._ts_tree_cursor_reset_wasm = wasmExports.ts_tree_cursor_reset_wasm)(e), _ts_tree_cursor_reset_to_wasm = Module._ts_tree_cursor_reset_to_wasm = (e, t) => (_ts_tree_cursor_reset_to_wasm = Module._ts_tree_cursor_reset_to_wasm = wasmExports.ts_tree_cursor_reset_to_wasm)(e, t), _ts_tree_cursor_goto_first_child_wasm = Module._ts_tree_cursor_goto_first_child_wasm = (e) => (_ts_tree_cursor_goto_first_child_wasm = Module._ts_tree_cursor_goto_first_child_wasm = wasmExports.ts_tree_cursor_goto_first_child_wasm)(e), _ts_tree_cursor_goto_last_child_wasm = Module._ts_tree_cursor_goto_last_child_wasm = (e) => (_ts_tree_cursor_goto_last_child_wasm = Module._ts_tree_cursor_goto_last_child_wasm = wasmExports.ts_tree_cursor_goto_last_child_wasm)(e), _ts_tree_cursor_goto_first_child_for_index_wasm = Module._ts_tree_cursor_goto_first_child_for_index_wasm = (e) => (_ts_tree_cursor_goto_first_child_for_index_wasm = Module._ts_tree_cursor_goto_first_child_for_index_wasm = wasmExports.ts_tree_cursor_goto_first_child_for_index_wasm)(e), _ts_tree_cursor_goto_first_child_for_position_wasm = Module._ts_tree_cursor_goto_first_child_for_position_wasm = (e) => (_ts_tree_cursor_goto_first_child_for_position_wasm = Module._ts_tree_cursor_goto_first_child_for_position_wasm = wasmExports.ts_tree_cursor_goto_first_child_for_position_wasm)(e), _ts_tree_cursor_goto_next_sibling_wasm = Module._ts_tree_cursor_goto_next_sibling_wasm = (e) => (_ts_tree_cursor_goto_next_sibling_wasm = Module._ts_tree_cursor_goto_next_sibling_wasm = wasmExports.ts_tree_cursor_goto_next_sibling_wasm)(e), _ts_tree_cursor_goto_previous_sibling_wasm = Module._ts_tree_cursor_goto_previous_sibling_wasm = (e) => (_ts_tree_cursor_goto_previous_sibling_wasm = Module._ts_tree_cursor_goto_previous_sibling_wasm = wasmExports.ts_tree_cursor_goto_previous_sibling_wasm)(e), _ts_tree_cursor_goto_descendant_wasm = Module._ts_tree_cursor_goto_descendant_wasm = (e, t) => (_ts_tree_cursor_goto_descendant_wasm = Module._ts_tree_cursor_goto_descendant_wasm = wasmExports.ts_tree_cursor_goto_descendant_wasm)(e, t), _ts_tree_cursor_goto_parent_wasm = Module._ts_tree_cursor_goto_parent_wasm = (e) => (_ts_tree_cursor_goto_parent_wasm = Module._ts_tree_cursor_goto_parent_wasm = wasmExports.ts_tree_cursor_goto_parent_wasm)(e), _ts_tree_cursor_current_node_type_id_wasm = Module._ts_tree_cursor_current_node_type_id_wasm = (e) => (_ts_tree_cursor_current_node_type_id_wasm = Module._ts_tree_cursor_current_node_type_id_wasm = wasmExports.ts_tree_cursor_current_node_type_id_wasm)(e), _ts_tree_cursor_current_node_state_id_wasm = Module._ts_tree_cursor_current_node_state_id_wasm = (e) => (_ts_tree_cursor_current_node_state_id_wasm = Module._ts_tree_cursor_current_node_state_id_wasm = wasmExports.ts_tree_cursor_current_node_state_id_wasm)(e), _ts_tree_cursor_current_node_is_named_wasm = Module._ts_tree_cursor_current_node_is_named_wasm = (e) => (_ts_tree_cursor_current_node_is_named_wasm = Module._ts_tree_cursor_current_node_is_named_wasm = wasmExports.ts_tree_cursor_current_node_is_named_wasm)(e), _ts_tree_cursor_current_node_is_missing_wasm = Module._ts_tree_cursor_current_node_is_missing_wasm = (e) => (_ts_tree_cursor_current_node_is_missing_wasm = Module._ts_tree_cursor_current_node_is_missing_wasm = wasmExports.ts_tree_cursor_current_node_is_missing_wasm)(e), _ts_tree_cursor_current_node_id_wasm = Module._ts_tree_cursor_current_node_id_wasm = (e) => (_ts_tree_cursor_current_node_id_wasm = Module._ts_tree_cursor_current_node_id_wasm = wasmExports.ts_tree_cursor_current_node_id_wasm)(e), _ts_tree_cursor_start_position_wasm = Module._ts_tree_cursor_start_position_wasm = (e) => (_ts_tree_cursor_start_position_wasm = Module._ts_tree_cursor_start_position_wasm = wasmExports.ts_tree_cursor_start_position_wasm)(e), _ts_tree_cursor_end_position_wasm = Module._ts_tree_cursor_end_position_wasm = (e) => (_ts_tree_cursor_end_position_wasm = Module._ts_tree_cursor_end_position_wasm = wasmExports.ts_tree_cursor_end_position_wasm)(e), _ts_tree_cursor_start_index_wasm = Module._ts_tree_cursor_start_index_wasm = (e) => (_ts_tree_cursor_start_index_wasm = Module._ts_tree_cursor_start_index_wasm = wasmExports.ts_tree_cursor_start_index_wasm)(e), _ts_tree_cursor_end_index_wasm = Module._ts_tree_cursor_end_index_wasm = (e) => (_ts_tree_cursor_end_index_wasm = Module._ts_tree_cursor_end_index_wasm = wasmExports.ts_tree_cursor_end_index_wasm)(e), _ts_tree_cursor_current_field_id_wasm = Module._ts_tree_cursor_current_field_id_wasm = (e) => (_ts_tree_cursor_current_field_id_wasm = Module._ts_tree_cursor_current_field_id_wasm = wasmExports.ts_tree_cursor_current_field_id_wasm)(e), _ts_tree_cursor_current_depth_wasm = Module._ts_tree_cursor_current_depth_wasm = (e) => (_ts_tree_cursor_current_depth_wasm = Module._ts_tree_cursor_current_depth_wasm = wasmExports.ts_tree_cursor_current_depth_wasm)(e), _ts_tree_cursor_current_descendant_index_wasm = Module._ts_tree_cursor_current_descendant_index_wasm = (e) => (_ts_tree_cursor_current_descendant_index_wasm = Module._ts_tree_cursor_current_descendant_index_wasm = wasmExports.ts_tree_cursor_current_descendant_index_wasm)(e), _ts_tree_cursor_current_node_wasm = Module._ts_tree_cursor_current_node_wasm = (e) => (_ts_tree_cursor_current_node_wasm = Module._ts_tree_cursor_current_node_wasm = wasmExports.ts_tree_cursor_current_node_wasm)(e), _ts_node_symbol_wasm = Module._ts_node_symbol_wasm = (e) => (_ts_node_symbol_wasm = Module._ts_node_symbol_wasm = wasmExports.ts_node_symbol_wasm)(e), _ts_node_field_name_for_child_wasm = Module._ts_node_field_name_for_child_wasm = (e, t) => (_ts_node_field_name_for_child_wasm = Module._ts_node_field_name_for_child_wasm = wasmExports.ts_node_field_name_for_child_wasm)(e, t), _ts_node_children_by_field_id_wasm = Module._ts_node_children_by_field_id_wasm = (e, t) => (_ts_node_children_by_field_id_wasm = Module._ts_node_children_by_field_id_wasm = wasmExports.ts_node_children_by_field_id_wasm)(e, t), _ts_node_first_child_for_byte_wasm = Module._ts_node_first_child_for_byte_wasm = (e) => (_ts_node_first_child_for_byte_wasm = Module._ts_node_first_child_for_byte_wasm = wasmExports.ts_node_first_child_for_byte_wasm)(e), _ts_node_first_named_child_for_byte_wasm = Module._ts_node_first_named_child_for_byte_wasm = (e) => (_ts_node_first_named_child_for_byte_wasm = Module._ts_node_first_named_child_for_byte_wasm = wasmExports.ts_node_first_named_child_for_byte_wasm)(e), _ts_node_grammar_symbol_wasm = Module._ts_node_grammar_symbol_wasm = (e) => (_ts_node_grammar_symbol_wasm = Module._ts_node_grammar_symbol_wasm = wasmExports.ts_node_grammar_symbol_wasm)(e), _ts_node_child_count_wasm = Module._ts_node_child_count_wasm = (e) => (_ts_node_child_count_wasm = Module._ts_node_child_count_wasm = wasmExports.ts_node_child_count_wasm)(e), _ts_node_named_child_count_wasm = Module._ts_node_named_child_count_wasm = (e) => (_ts_node_named_child_count_wasm = Module._ts_node_named_child_count_wasm = wasmExports.ts_node_named_child_count_wasm)(e), _ts_node_child_wasm = Module._ts_node_child_wasm = (e, t) => (_ts_node_child_wasm = Module._ts_node_child_wasm = wasmExports.ts_node_child_wasm)(e, t), _ts_node_named_child_wasm = Module._ts_node_named_child_wasm = (e, t) => (_ts_node_named_child_wasm = Module._ts_node_named_child_wasm = wasmExports.ts_node_named_child_wasm)(e, t), _ts_node_child_by_field_id_wasm = Module._ts_node_child_by_field_id_wasm = (e, t) => (_ts_node_child_by_field_id_wasm = Module._ts_node_child_by_field_id_wasm = wasmExports.ts_node_child_by_field_id_wasm)(e, t), _ts_node_next_sibling_wasm = Module._ts_node_next_sibling_wasm = (e) => (_ts_node_next_sibling_wasm = Module._ts_node_next_sibling_wasm = wasmExports.ts_node_next_sibling_wasm)(e), _ts_node_prev_sibling_wasm = Module._ts_node_prev_sibling_wasm = (e) => (_ts_node_prev_sibling_wasm = Module._ts_node_prev_sibling_wasm = wasmExports.ts_node_prev_sibling_wasm)(e), _ts_node_next_named_sibling_wasm = Module._ts_node_next_named_sibling_wasm = (e) => (_ts_node_next_named_sibling_wasm = Module._ts_node_next_named_sibling_wasm = wasmExports.ts_node_next_named_sibling_wasm)(e), _ts_node_prev_named_sibling_wasm = Module._ts_node_prev_named_sibling_wasm = (e) => (_ts_node_prev_named_sibling_wasm = Module._ts_node_prev_named_sibling_wasm = wasmExports.ts_node_prev_named_sibling_wasm)(e), _ts_node_descendant_count_wasm = Module._ts_node_descendant_count_wasm = (e) => (_ts_node_descendant_count_wasm = Module._ts_node_descendant_count_wasm = wasmExports.ts_node_descendant_count_wasm)(e), _ts_node_parent_wasm = Module._ts_node_parent_wasm = (e) => (_ts_node_parent_wasm = Module._ts_node_parent_wasm = wasmExports.ts_node_parent_wasm)(e), _ts_node_descendant_for_index_wasm = Module._ts_node_descendant_for_index_wasm = (e) => (_ts_node_descendant_for_index_wasm = Module._ts_node_descendant_for_index_wasm = wasmExports.ts_node_descendant_for_index_wasm)(e), _ts_node_named_descendant_for_index_wasm = Module._ts_node_named_descendant_for_index_wasm = (e) => (_ts_node_named_descendant_for_index_wasm = Module._ts_node_named_descendant_for_index_wasm = wasmExports.ts_node_named_descendant_for_index_wasm)(e), _ts_node_descendant_for_position_wasm = Module._ts_node_descendant_for_position_wasm = (e) => (_ts_node_descendant_for_position_wasm = Module._ts_node_descendant_for_position_wasm = wasmExports.ts_node_descendant_for_position_wasm)(e), _ts_node_named_descendant_for_position_wasm = Module._ts_node_named_descendant_for_position_wasm = (e) => (_ts_node_named_descendant_for_position_wasm = Module._ts_node_named_descendant_for_position_wasm = wasmExports.ts_node_named_descendant_for_position_wasm)(e), _ts_node_start_point_wasm = Module._ts_node_start_point_wasm = (e) => (_ts_node_start_point_wasm = Module._ts_node_start_point_wasm = wasmExports.ts_node_start_point_wasm)(e), _ts_node_end_point_wasm = Module._ts_node_end_point_wasm = (e) => (_ts_node_end_point_wasm = Module._ts_node_end_point_wasm = wasmExports.ts_node_end_point_wasm)(e), _ts_node_start_index_wasm = Module._ts_node_start_index_wasm = (e) => (_ts_node_start_index_wasm = Module._ts_node_start_index_wasm = wasmExports.ts_node_start_index_wasm)(e), _ts_node_end_index_wasm = Module._ts_node_end_index_wasm = (e) => (_ts_node_end_index_wasm = Module._ts_node_end_index_wasm = wasmExports.ts_node_end_index_wasm)(e), _ts_node_to_string_wasm = Module._ts_node_to_string_wasm = (e) => (_ts_node_to_string_wasm = Module._ts_node_to_string_wasm = wasmExports.ts_node_to_string_wasm)(e), _ts_node_children_wasm = Module._ts_node_children_wasm = (e) => (_ts_node_children_wasm = Module._ts_node_children_wasm = wasmExports.ts_node_children_wasm)(e), _ts_node_named_children_wasm = Module._ts_node_named_children_wasm = (e) => (_ts_node_named_children_wasm = Module._ts_node_named_children_wasm = wasmExports.ts_node_named_children_wasm)(e), _ts_node_descendants_of_type_wasm = Module._ts_node_descendants_of_type_wasm = (e, t, _, s, r, a, o) => (_ts_node_descendants_of_type_wasm = Module._ts_node_descendants_of_type_wasm = wasmExports.ts_node_descendants_of_type_wasm)(e, t, _, s, r, a, o), _ts_node_is_named_wasm = Module._ts_node_is_named_wasm = (e) => (_ts_node_is_named_wasm = Module._ts_node_is_named_wasm = wasmExports.ts_node_is_named_wasm)(e), _ts_node_has_changes_wasm = Module._ts_node_has_changes_wasm = (e) => (_ts_node_has_changes_wasm = Module._ts_node_has_changes_wasm = wasmExports.ts_node_has_changes_wasm)(e), _ts_node_has_error_wasm = Module._ts_node_has_error_wasm = (e) => (_ts_node_has_error_wasm = Module._ts_node_has_error_wasm = wasmExports.ts_node_has_error_wasm)(e), _ts_node_is_error_wasm = Module._ts_node_is_error_wasm = (e) => (_ts_node_is_error_wasm = Module._ts_node_is_error_wasm = wasmExports.ts_node_is_error_wasm)(e), _ts_node_is_missing_wasm = Module._ts_node_is_missing_wasm = (e) => (_ts_node_is_missing_wasm = Module._ts_node_is_missing_wasm = wasmExports.ts_node_is_missing_wasm)(e), _ts_node_is_extra_wasm = Module._ts_node_is_extra_wasm = (e) => (_ts_node_is_extra_wasm = Module._ts_node_is_extra_wasm = wasmExports.ts_node_is_extra_wasm)(e), _ts_node_parse_state_wasm = Module._ts_node_parse_state_wasm = (e) => (_ts_node_parse_state_wasm = Module._ts_node_parse_state_wasm = wasmExports.ts_node_parse_state_wasm)(e), _ts_node_next_parse_state_wasm = Module._ts_node_next_parse_state_wasm = (e) => (_ts_node_next_parse_state_wasm = Module._ts_node_next_parse_state_wasm = wasmExports.ts_node_next_parse_state_wasm)(e), _ts_query_matches_wasm = Module._ts_query_matches_wasm = (e, t, _, s, r, a, o, n, l, d) => (_ts_query_matches_wasm = Module._ts_query_matches_wasm = wasmExports.ts_query_matches_wasm)(e, t, _, s, r, a, o, n, l, d), _ts_query_captures_wasm = Module._ts_query_captures_wasm = (e, t, _, s, r, a, o, n, l, d) => (_ts_query_captures_wasm = Module._ts_query_captures_wasm = wasmExports.ts_query_captures_wasm)(e, t, _, s, r, a, o, n, l, d), _iswalpha = Module._iswalpha = (e) => (_iswalpha = Module._iswalpha = wasmExports.iswalpha)(e), _iswblank = Module._iswblank = (e) => (_iswblank = Module._iswblank = wasmExports.iswblank)(e), _iswdigit = Module._iswdigit = (e) => (_iswdigit = Module._iswdigit = wasmExports.iswdigit)(e), _iswlower = Module._iswlower = (e) => (_iswlower = Module._iswlower = wasmExports.iswlower)(e), _iswupper = Module._iswupper = (e) => (_iswupper = Module._iswupper = wasmExports.iswupper)(e), _iswxdigit = Module._iswxdigit = (e) => (_iswxdigit = Module._iswxdigit = wasmExports.iswxdigit)(e), _memchr = Module._memchr = (e, t, _) => (_memchr = Module._memchr = wasmExports.memchr)(e, t, _), _strlen = Module._strlen = (e) => (_strlen = Module._strlen = wasmExports.strlen)(e), _strcmp = Module._strcmp = (e, t) => (_strcmp = Module._strcmp = wasmExports.strcmp)(e, t), _strncat = Module._strncat = (e, t, _) => (_strncat = Module._strncat = wasmExports.strncat)(e, t, _), _strncpy = Module._strncpy = (e, t, _) => (_strncpy = Module._strncpy = wasmExports.strncpy)(e, t, _), _towlower = Module._towlower = (e) => (_towlower = Module._towlower = wasmExports.towlower)(e), _towupper = Module._towupper = (e) => (_towupper = Module._towupper = wasmExports.towupper)(e), _setThrew = (e, t) => (_setThrew = wasmExports.setThrew)(e, t), stackSave = () => (stackSave = wasmExports.stackSave)(), stackRestore = (e) => (stackRestore = wasmExports.stackRestore)(e), stackAlloc = (e) => (stackAlloc = wasmExports.stackAlloc)(e), dynCall_jiji = Module.dynCall_jiji = (e, t, _, s, r) => (dynCall_jiji = Module.dynCall_jiji = wasmExports.dynCall_jiji)(e, t, _, s, r), _orig$ts_parser_timeout_micros = Module._orig$ts_parser_timeout_micros = (e) => (_orig$ts_parser_timeout_micros = Module._orig$ts_parser_timeout_micros = wasmExports.orig$ts_parser_timeout_micros)(e), _orig$ts_parser_set_timeout_micros = Module._orig$ts_parser_set_timeout_micros = (e, t) => (_orig$ts_parser_set_timeout_micros = Module._orig$ts_parser_set_timeout_micros = wasmExports.orig$ts_parser_set_timeout_micros)(e, t), calledRun;
              function callMain(e = []) {
                var t = resolveGlobalSymbol("main").sym;
                if (t) {
                  e.unshift(thisProgram);
                  var _ = e.length, s = stackAlloc(4 * (_ + 1)), r = s;
                  e.forEach((e2) => {
                    HEAPU32[r >> 2] = stringToUTF8OnStack(e2), r += 4;
                  }), HEAPU32[r >> 2] = 0;
                  try {
                    var a = t(_, s);
                    return exitJS(a, true), a;
                  } catch (e2) {
                    return handleException(e2);
                  }
                }
              }
              function run(e = arguments_) {
                function t() {
                  calledRun || (calledRun = true, Module.calledRun = true, ABORT || (initRuntime(), preMain(), Module.onRuntimeInitialized && Module.onRuntimeInitialized(), shouldRunNow && callMain(e), postRun()));
                }
                runDependencies > 0 || (preRun(), runDependencies > 0 || (Module.setStatus ? (Module.setStatus("Running..."), setTimeout(function() {
                  setTimeout(function() {
                    Module.setStatus("");
                  }, 1), t();
                }, 1)) : t()));
              }
              if (Module.AsciiToString = AsciiToString, Module.stringToUTF16 = stringToUTF16, dependenciesFulfilled = function e() {
                calledRun || run(), calledRun || (dependenciesFulfilled = e);
              }, Module.preInit) for ("function" == typeof Module.preInit && (Module.preInit = [Module.preInit]); Module.preInit.length > 0; ) Module.preInit.pop()();
              var shouldRunNow = true;
              Module.noInitialRun && (shouldRunNow = false), run();
              const C = Module, INTERNAL = {}, SIZE_OF_INT = 4, SIZE_OF_CURSOR = 4 * SIZE_OF_INT, SIZE_OF_NODE = 5 * SIZE_OF_INT, SIZE_OF_POINT = 2 * SIZE_OF_INT, SIZE_OF_RANGE = 2 * SIZE_OF_INT + 2 * SIZE_OF_POINT, ZERO_POINT = { row: 0, column: 0 }, QUERY_WORD_REGEX = /[\w-.]*/g, PREDICATE_STEP_TYPE_CAPTURE = 1, PREDICATE_STEP_TYPE_STRING = 2, LANGUAGE_FUNCTION_REGEX = /^_?tree_sitter_\w+/;
              let VERSION, MIN_COMPATIBLE_VERSION, TRANSFER_BUFFER, currentParseCallback, currentLogCallback;
              class ParserImpl {
                static init() {
                  TRANSFER_BUFFER = C._ts_init(), VERSION = getValue(TRANSFER_BUFFER, "i32"), MIN_COMPATIBLE_VERSION = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32");
                }
                initialize() {
                  C._ts_parser_new_wasm(), this[0] = getValue(TRANSFER_BUFFER, "i32"), this[1] = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32");
                }
                delete() {
                  C._ts_parser_delete(this[0]), C._free(this[1]), this[0] = 0, this[1] = 0;
                }
                setLanguage(e) {
                  let t;
                  if (e) {
                    if (e.constructor !== Language) throw new Error("Argument must be a Language");
                    {
                      t = e[0];
                      const _ = C._ts_language_version(t);
                      if (_ < MIN_COMPATIBLE_VERSION || VERSION < _) throw new Error(`Incompatible language version ${_}. Compatibility range ${MIN_COMPATIBLE_VERSION} through ${VERSION}.`);
                    }
                  } else t = 0, e = null;
                  return this.language = e, C._ts_parser_set_language(this[0], t), this;
                }
                getLanguage() {
                  return this.language;
                }
                parse(e, t, _) {
                  if ("string" == typeof e) currentParseCallback = (t2, _2) => e.slice(t2);
                  else {
                    if ("function" != typeof e) throw new Error("Argument must be a string or a function");
                    currentParseCallback = e;
                  }
                  this.logCallback ? (currentLogCallback = this.logCallback, C._ts_parser_enable_logger_wasm(this[0], 1)) : (currentLogCallback = null, C._ts_parser_enable_logger_wasm(this[0], 0));
                  let s = 0, r = 0;
                  if (_?.includedRanges) {
                    s = _.includedRanges.length, r = C._calloc(s, SIZE_OF_RANGE);
                    let e2 = r;
                    for (let t2 = 0; t2 < s; t2++) marshalRange(e2, _.includedRanges[t2]), e2 += SIZE_OF_RANGE;
                  }
                  const a = C._ts_parser_parse_wasm(this[0], this[1], t ? t[0] : 0, r, s);
                  if (!a) throw currentParseCallback = null, currentLogCallback = null, new Error("Parsing failed");
                  const o = new Tree(INTERNAL, a, this.language, currentParseCallback);
                  return currentParseCallback = null, currentLogCallback = null, o;
                }
                reset() {
                  C._ts_parser_reset(this[0]);
                }
                getIncludedRanges() {
                  C._ts_parser_included_ranges_wasm(this[0]);
                  const e = getValue(TRANSFER_BUFFER, "i32"), t = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32"), _ = new Array(e);
                  if (e > 0) {
                    let s = t;
                    for (let t2 = 0; t2 < e; t2++) _[t2] = unmarshalRange(s), s += SIZE_OF_RANGE;
                    C._free(t);
                  }
                  return _;
                }
                getTimeoutMicros() {
                  return C._ts_parser_timeout_micros(this[0]);
                }
                setTimeoutMicros(e) {
                  C._ts_parser_set_timeout_micros(this[0], e);
                }
                setLogger(e) {
                  if (e) {
                    if ("function" != typeof e) throw new Error("Logger callback must be a function");
                  } else e = null;
                  return this.logCallback = e, this;
                }
                getLogger() {
                  return this.logCallback;
                }
              }
              class Tree {
                constructor(e, t, _, s) {
                  assertInternal(e), this[0] = t, this.language = _, this.textCallback = s;
                }
                copy() {
                  const e = C._ts_tree_copy(this[0]);
                  return new Tree(INTERNAL, e, this.language, this.textCallback);
                }
                delete() {
                  C._ts_tree_delete(this[0]), this[0] = 0;
                }
                edit(e) {
                  marshalEdit(e), C._ts_tree_edit_wasm(this[0]);
                }
                get rootNode() {
                  return C._ts_tree_root_node_wasm(this[0]), unmarshalNode(this);
                }
                rootNodeWithOffset(e, t) {
                  const _ = TRANSFER_BUFFER + SIZE_OF_NODE;
                  return setValue(_, e, "i32"), marshalPoint(_ + SIZE_OF_INT, t), C._ts_tree_root_node_with_offset_wasm(this[0]), unmarshalNode(this);
                }
                getLanguage() {
                  return this.language;
                }
                walk() {
                  return this.rootNode.walk();
                }
                getChangedRanges(e) {
                  if (e.constructor !== Tree) throw new TypeError("Argument must be a Tree");
                  C._ts_tree_get_changed_ranges_wasm(this[0], e[0]);
                  const t = getValue(TRANSFER_BUFFER, "i32"), _ = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32"), s = new Array(t);
                  if (t > 0) {
                    let e2 = _;
                    for (let _2 = 0; _2 < t; _2++) s[_2] = unmarshalRange(e2), e2 += SIZE_OF_RANGE;
                    C._free(_);
                  }
                  return s;
                }
                getIncludedRanges() {
                  C._ts_tree_included_ranges_wasm(this[0]);
                  const e = getValue(TRANSFER_BUFFER, "i32"), t = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32"), _ = new Array(e);
                  if (e > 0) {
                    let s = t;
                    for (let t2 = 0; t2 < e; t2++) _[t2] = unmarshalRange(s), s += SIZE_OF_RANGE;
                    C._free(t);
                  }
                  return _;
                }
              }
              class Node {
                constructor(e, t) {
                  assertInternal(e), this.tree = t;
                }
                get typeId() {
                  return marshalNode(this), C._ts_node_symbol_wasm(this.tree[0]);
                }
                get grammarId() {
                  return marshalNode(this), C._ts_node_grammar_symbol_wasm(this.tree[0]);
                }
                get type() {
                  return this.tree.language.types[this.typeId] || "ERROR";
                }
                get grammarType() {
                  return this.tree.language.types[this.grammarId] || "ERROR";
                }
                get endPosition() {
                  return marshalNode(this), C._ts_node_end_point_wasm(this.tree[0]), unmarshalPoint(TRANSFER_BUFFER);
                }
                get endIndex() {
                  return marshalNode(this), C._ts_node_end_index_wasm(this.tree[0]);
                }
                get text() {
                  return getText(this.tree, this.startIndex, this.endIndex);
                }
                get parseState() {
                  return marshalNode(this), C._ts_node_parse_state_wasm(this.tree[0]);
                }
                get nextParseState() {
                  return marshalNode(this), C._ts_node_next_parse_state_wasm(this.tree[0]);
                }
                get isNamed() {
                  return marshalNode(this), 1 === C._ts_node_is_named_wasm(this.tree[0]);
                }
                get hasError() {
                  return marshalNode(this), 1 === C._ts_node_has_error_wasm(this.tree[0]);
                }
                get hasChanges() {
                  return marshalNode(this), 1 === C._ts_node_has_changes_wasm(this.tree[0]);
                }
                get isError() {
                  return marshalNode(this), 1 === C._ts_node_is_error_wasm(this.tree[0]);
                }
                get isMissing() {
                  return marshalNode(this), 1 === C._ts_node_is_missing_wasm(this.tree[0]);
                }
                get isExtra() {
                  return marshalNode(this), 1 === C._ts_node_is_extra_wasm(this.tree[0]);
                }
                equals(e) {
                  return this.id === e.id;
                }
                child(e) {
                  return marshalNode(this), C._ts_node_child_wasm(this.tree[0], e), unmarshalNode(this.tree);
                }
                namedChild(e) {
                  return marshalNode(this), C._ts_node_named_child_wasm(this.tree[0], e), unmarshalNode(this.tree);
                }
                childForFieldId(e) {
                  return marshalNode(this), C._ts_node_child_by_field_id_wasm(this.tree[0], e), unmarshalNode(this.tree);
                }
                childForFieldName(e) {
                  const t = this.tree.language.fields.indexOf(e);
                  return -1 !== t ? this.childForFieldId(t) : null;
                }
                fieldNameForChild(e) {
                  marshalNode(this);
                  const t = C._ts_node_field_name_for_child_wasm(this.tree[0], e);
                  if (!t) return null;
                  return AsciiToString(t);
                }
                childrenForFieldName(e) {
                  const t = this.tree.language.fields.indexOf(e);
                  return -1 !== t && 0 !== t ? this.childrenForFieldId(t) : [];
                }
                childrenForFieldId(e) {
                  marshalNode(this), C._ts_node_children_by_field_id_wasm(this.tree[0], e);
                  const t = getValue(TRANSFER_BUFFER, "i32"), _ = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32"), s = new Array(t);
                  if (t > 0) {
                    let e2 = _;
                    for (let _2 = 0; _2 < t; _2++) s[_2] = unmarshalNode(this.tree, e2), e2 += SIZE_OF_NODE;
                    C._free(_);
                  }
                  return s;
                }
                firstChildForIndex(e) {
                  marshalNode(this);
                  return setValue(TRANSFER_BUFFER + SIZE_OF_NODE, e, "i32"), C._ts_node_first_child_for_byte_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                firstNamedChildForIndex(e) {
                  marshalNode(this);
                  return setValue(TRANSFER_BUFFER + SIZE_OF_NODE, e, "i32"), C._ts_node_first_named_child_for_byte_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                get childCount() {
                  return marshalNode(this), C._ts_node_child_count_wasm(this.tree[0]);
                }
                get namedChildCount() {
                  return marshalNode(this), C._ts_node_named_child_count_wasm(this.tree[0]);
                }
                get firstChild() {
                  return this.child(0);
                }
                get firstNamedChild() {
                  return this.namedChild(0);
                }
                get lastChild() {
                  return this.child(this.childCount - 1);
                }
                get lastNamedChild() {
                  return this.namedChild(this.namedChildCount - 1);
                }
                get children() {
                  if (!this._children) {
                    marshalNode(this), C._ts_node_children_wasm(this.tree[0]);
                    const e = getValue(TRANSFER_BUFFER, "i32"), t = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32");
                    if (this._children = new Array(e), e > 0) {
                      let _ = t;
                      for (let t2 = 0; t2 < e; t2++) this._children[t2] = unmarshalNode(this.tree, _), _ += SIZE_OF_NODE;
                      C._free(t);
                    }
                  }
                  return this._children;
                }
                get namedChildren() {
                  if (!this._namedChildren) {
                    marshalNode(this), C._ts_node_named_children_wasm(this.tree[0]);
                    const e = getValue(TRANSFER_BUFFER, "i32"), t = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32");
                    if (this._namedChildren = new Array(e), e > 0) {
                      let _ = t;
                      for (let t2 = 0; t2 < e; t2++) this._namedChildren[t2] = unmarshalNode(this.tree, _), _ += SIZE_OF_NODE;
                      C._free(t);
                    }
                  }
                  return this._namedChildren;
                }
                descendantsOfType(e, t, _) {
                  Array.isArray(e) || (e = [e]), t || (t = ZERO_POINT), _ || (_ = ZERO_POINT);
                  const s = [], r = this.tree.language.types;
                  for (let t2 = 0, _2 = r.length; t2 < _2; t2++) e.includes(r[t2]) && s.push(t2);
                  const a = C._malloc(SIZE_OF_INT * s.length);
                  for (let e2 = 0, t2 = s.length; e2 < t2; e2++) setValue(a + e2 * SIZE_OF_INT, s[e2], "i32");
                  marshalNode(this), C._ts_node_descendants_of_type_wasm(this.tree[0], a, s.length, t.row, t.column, _.row, _.column);
                  const o = getValue(TRANSFER_BUFFER, "i32"), n = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32"), l = new Array(o);
                  if (o > 0) {
                    let e2 = n;
                    for (let t2 = 0; t2 < o; t2++) l[t2] = unmarshalNode(this.tree, e2), e2 += SIZE_OF_NODE;
                  }
                  return C._free(n), C._free(a), l;
                }
                get nextSibling() {
                  return marshalNode(this), C._ts_node_next_sibling_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                get previousSibling() {
                  return marshalNode(this), C._ts_node_prev_sibling_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                get nextNamedSibling() {
                  return marshalNode(this), C._ts_node_next_named_sibling_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                get previousNamedSibling() {
                  return marshalNode(this), C._ts_node_prev_named_sibling_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                get descendantCount() {
                  return marshalNode(this), C._ts_node_descendant_count_wasm(this.tree[0]);
                }
                get parent() {
                  return marshalNode(this), C._ts_node_parent_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                descendantForIndex(e, t = e) {
                  if ("number" != typeof e || "number" != typeof t) throw new Error("Arguments must be numbers");
                  marshalNode(this);
                  const _ = TRANSFER_BUFFER + SIZE_OF_NODE;
                  return setValue(_, e, "i32"), setValue(_ + SIZE_OF_INT, t, "i32"), C._ts_node_descendant_for_index_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                namedDescendantForIndex(e, t = e) {
                  if ("number" != typeof e || "number" != typeof t) throw new Error("Arguments must be numbers");
                  marshalNode(this);
                  const _ = TRANSFER_BUFFER + SIZE_OF_NODE;
                  return setValue(_, e, "i32"), setValue(_ + SIZE_OF_INT, t, "i32"), C._ts_node_named_descendant_for_index_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                descendantForPosition(e, t = e) {
                  if (!isPoint(e) || !isPoint(t)) throw new Error("Arguments must be {row, column} objects");
                  marshalNode(this);
                  const _ = TRANSFER_BUFFER + SIZE_OF_NODE;
                  return marshalPoint(_, e), marshalPoint(_ + SIZE_OF_POINT, t), C._ts_node_descendant_for_position_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                namedDescendantForPosition(e, t = e) {
                  if (!isPoint(e) || !isPoint(t)) throw new Error("Arguments must be {row, column} objects");
                  marshalNode(this);
                  const _ = TRANSFER_BUFFER + SIZE_OF_NODE;
                  return marshalPoint(_, e), marshalPoint(_ + SIZE_OF_POINT, t), C._ts_node_named_descendant_for_position_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                walk() {
                  return marshalNode(this), C._ts_tree_cursor_new_wasm(this.tree[0]), new TreeCursor(INTERNAL, this.tree);
                }
                toString() {
                  marshalNode(this);
                  const e = C._ts_node_to_string_wasm(this.tree[0]), t = AsciiToString(e);
                  return C._free(e), t;
                }
              }
              class TreeCursor {
                constructor(e, t) {
                  assertInternal(e), this.tree = t, unmarshalTreeCursor(this);
                }
                delete() {
                  marshalTreeCursor(this), C._ts_tree_cursor_delete_wasm(this.tree[0]), this[0] = this[1] = this[2] = 0;
                }
                reset(e) {
                  marshalNode(e), marshalTreeCursor(this, TRANSFER_BUFFER + SIZE_OF_NODE), C._ts_tree_cursor_reset_wasm(this.tree[0]), unmarshalTreeCursor(this);
                }
                resetTo(e) {
                  marshalTreeCursor(this, TRANSFER_BUFFER), marshalTreeCursor(e, TRANSFER_BUFFER + SIZE_OF_CURSOR), C._ts_tree_cursor_reset_to_wasm(this.tree[0], e.tree[0]), unmarshalTreeCursor(this);
                }
                get nodeType() {
                  return this.tree.language.types[this.nodeTypeId] || "ERROR";
                }
                get nodeTypeId() {
                  return marshalTreeCursor(this), C._ts_tree_cursor_current_node_type_id_wasm(this.tree[0]);
                }
                get nodeStateId() {
                  return marshalTreeCursor(this), C._ts_tree_cursor_current_node_state_id_wasm(this.tree[0]);
                }
                get nodeId() {
                  return marshalTreeCursor(this), C._ts_tree_cursor_current_node_id_wasm(this.tree[0]);
                }
                get nodeIsNamed() {
                  return marshalTreeCursor(this), 1 === C._ts_tree_cursor_current_node_is_named_wasm(this.tree[0]);
                }
                get nodeIsMissing() {
                  return marshalTreeCursor(this), 1 === C._ts_tree_cursor_current_node_is_missing_wasm(this.tree[0]);
                }
                get nodeText() {
                  marshalTreeCursor(this);
                  const e = C._ts_tree_cursor_start_index_wasm(this.tree[0]), t = C._ts_tree_cursor_end_index_wasm(this.tree[0]);
                  return getText(this.tree, e, t);
                }
                get startPosition() {
                  return marshalTreeCursor(this), C._ts_tree_cursor_start_position_wasm(this.tree[0]), unmarshalPoint(TRANSFER_BUFFER);
                }
                get endPosition() {
                  return marshalTreeCursor(this), C._ts_tree_cursor_end_position_wasm(this.tree[0]), unmarshalPoint(TRANSFER_BUFFER);
                }
                get startIndex() {
                  return marshalTreeCursor(this), C._ts_tree_cursor_start_index_wasm(this.tree[0]);
                }
                get endIndex() {
                  return marshalTreeCursor(this), C._ts_tree_cursor_end_index_wasm(this.tree[0]);
                }
                get currentNode() {
                  return marshalTreeCursor(this), C._ts_tree_cursor_current_node_wasm(this.tree[0]), unmarshalNode(this.tree);
                }
                get currentFieldId() {
                  return marshalTreeCursor(this), C._ts_tree_cursor_current_field_id_wasm(this.tree[0]);
                }
                get currentFieldName() {
                  return this.tree.language.fields[this.currentFieldId];
                }
                get currentDepth() {
                  return marshalTreeCursor(this), C._ts_tree_cursor_current_depth_wasm(this.tree[0]);
                }
                get currentDescendantIndex() {
                  return marshalTreeCursor(this), C._ts_tree_cursor_current_descendant_index_wasm(this.tree[0]);
                }
                gotoFirstChild() {
                  marshalTreeCursor(this);
                  const e = C._ts_tree_cursor_goto_first_child_wasm(this.tree[0]);
                  return unmarshalTreeCursor(this), 1 === e;
                }
                gotoLastChild() {
                  marshalTreeCursor(this);
                  const e = C._ts_tree_cursor_goto_last_child_wasm(this.tree[0]);
                  return unmarshalTreeCursor(this), 1 === e;
                }
                gotoFirstChildForIndex(e) {
                  marshalTreeCursor(this), setValue(TRANSFER_BUFFER + SIZE_OF_CURSOR, e, "i32");
                  const t = C._ts_tree_cursor_goto_first_child_for_index_wasm(this.tree[0]);
                  return unmarshalTreeCursor(this), 1 === t;
                }
                gotoFirstChildForPosition(e) {
                  marshalTreeCursor(this), marshalPoint(TRANSFER_BUFFER + SIZE_OF_CURSOR, e);
                  const t = C._ts_tree_cursor_goto_first_child_for_position_wasm(this.tree[0]);
                  return unmarshalTreeCursor(this), 1 === t;
                }
                gotoNextSibling() {
                  marshalTreeCursor(this);
                  const e = C._ts_tree_cursor_goto_next_sibling_wasm(this.tree[0]);
                  return unmarshalTreeCursor(this), 1 === e;
                }
                gotoPreviousSibling() {
                  marshalTreeCursor(this);
                  const e = C._ts_tree_cursor_goto_previous_sibling_wasm(this.tree[0]);
                  return unmarshalTreeCursor(this), 1 === e;
                }
                gotoDescendant(e) {
                  marshalTreeCursor(this), C._ts_tree_cursor_goto_descendant_wasm(this.tree[0], e), unmarshalTreeCursor(this);
                }
                gotoParent() {
                  marshalTreeCursor(this);
                  const e = C._ts_tree_cursor_goto_parent_wasm(this.tree[0]);
                  return unmarshalTreeCursor(this), 1 === e;
                }
              }
              class Language {
                constructor(e, t) {
                  assertInternal(e), this[0] = t, this.types = new Array(C._ts_language_symbol_count(this[0]));
                  for (let e2 = 0, t2 = this.types.length; e2 < t2; e2++) C._ts_language_symbol_type(this[0], e2) < 2 && (this.types[e2] = UTF8ToString(C._ts_language_symbol_name(this[0], e2)));
                  this.fields = new Array(C._ts_language_field_count(this[0]) + 1);
                  for (let e2 = 0, t2 = this.fields.length; e2 < t2; e2++) {
                    const t3 = C._ts_language_field_name_for_id(this[0], e2);
                    this.fields[e2] = 0 !== t3 ? UTF8ToString(t3) : null;
                  }
                }
                get version() {
                  return C._ts_language_version(this[0]);
                }
                get fieldCount() {
                  return this.fields.length - 1;
                }
                get stateCount() {
                  return C._ts_language_state_count(this[0]);
                }
                fieldIdForName(e) {
                  const t = this.fields.indexOf(e);
                  return -1 !== t ? t : null;
                }
                fieldNameForId(e) {
                  return this.fields[e] || null;
                }
                idForNodeType(e, t) {
                  const _ = lengthBytesUTF8(e), s = C._malloc(_ + 1);
                  stringToUTF8(e, s, _ + 1);
                  const r = C._ts_language_symbol_for_name(this[0], s, _, t);
                  return C._free(s), r || null;
                }
                get nodeTypeCount() {
                  return C._ts_language_symbol_count(this[0]);
                }
                nodeTypeForId(e) {
                  const t = C._ts_language_symbol_name(this[0], e);
                  return t ? UTF8ToString(t) : null;
                }
                nodeTypeIsNamed(e) {
                  return !!C._ts_language_type_is_named_wasm(this[0], e);
                }
                nodeTypeIsVisible(e) {
                  return !!C._ts_language_type_is_visible_wasm(this[0], e);
                }
                nextState(e, t) {
                  return C._ts_language_next_state(this[0], e, t);
                }
                lookaheadIterator(e) {
                  const t = C._ts_lookahead_iterator_new(this[0], e);
                  return t ? new LookaheadIterable(INTERNAL, t, this) : null;
                }
                query(e) {
                  const t = lengthBytesUTF8(e), _ = C._malloc(t + 1);
                  stringToUTF8(e, _, t + 1);
                  const s = C._ts_query_new(this[0], _, t, TRANSFER_BUFFER, TRANSFER_BUFFER + SIZE_OF_INT);
                  if (!s) {
                    const t2 = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32"), s2 = getValue(TRANSFER_BUFFER, "i32"), r2 = UTF8ToString(_, s2).length, a2 = e.substr(r2, 100).split("\n")[0];
                    let o2, n2 = a2.match(QUERY_WORD_REGEX)[0];
                    switch (t2) {
                      case 2:
                        o2 = new RangeError(`Bad node name '${n2}'`);
                        break;
                      case 3:
                        o2 = new RangeError(`Bad field name '${n2}'`);
                        break;
                      case 4:
                        o2 = new RangeError(`Bad capture name @${n2}`);
                        break;
                      case 5:
                        o2 = new TypeError(`Bad pattern structure at offset ${r2}: '${a2}'...`), n2 = "";
                        break;
                      default:
                        o2 = new SyntaxError(`Bad syntax at offset ${r2}: '${a2}'...`), n2 = "";
                    }
                    throw o2.index = r2, o2.length = n2.length, C._free(_), o2;
                  }
                  const r = C._ts_query_string_count(s), a = C._ts_query_capture_count(s), o = C._ts_query_pattern_count(s), n = new Array(a), l = new Array(r);
                  for (let e2 = 0; e2 < a; e2++) {
                    const t2 = C._ts_query_capture_name_for_id(s, e2, TRANSFER_BUFFER), _2 = getValue(TRANSFER_BUFFER, "i32");
                    n[e2] = UTF8ToString(t2, _2);
                  }
                  for (let e2 = 0; e2 < r; e2++) {
                    const t2 = C._ts_query_string_value_for_id(s, e2, TRANSFER_BUFFER), _2 = getValue(TRANSFER_BUFFER, "i32");
                    l[e2] = UTF8ToString(t2, _2);
                  }
                  const d = new Array(o), u = new Array(o), m = new Array(o), c = new Array(o), w = new Array(o);
                  for (let e2 = 0; e2 < o; e2++) {
                    const t2 = C._ts_query_predicates_for_pattern(s, e2, TRANSFER_BUFFER), _2 = getValue(TRANSFER_BUFFER, "i32");
                    c[e2] = [], w[e2] = [];
                    const r2 = [];
                    let a2 = t2;
                    for (let t3 = 0; t3 < _2; t3++) {
                      const t4 = getValue(a2, "i32");
                      a2 += SIZE_OF_INT;
                      const _3 = getValue(a2, "i32");
                      if (a2 += SIZE_OF_INT, t4 === PREDICATE_STEP_TYPE_CAPTURE) r2.push({ type: "capture", name: n[_3] });
                      else if (t4 === PREDICATE_STEP_TYPE_STRING) r2.push({ type: "string", value: l[_3] });
                      else if (r2.length > 0) {
                        if ("string" !== r2[0].type) throw new Error("Predicates must begin with a literal value");
                        const t5 = r2[0].value;
                        let _4, s2 = true, a3 = true;
                        switch (t5) {
                          case "any-not-eq?":
                          case "not-eq?":
                            s2 = false;
                          case "any-eq?":
                          case "eq?":
                            if (3 !== r2.length) throw new Error(`Wrong number of arguments to \`#${t5}\` predicate. Expected 2, got ${r2.length - 1}`);
                            if ("capture" !== r2[1].type) throw new Error(`First argument of \`#${t5}\` predicate must be a capture. Got "${r2[1].value}"`);
                            if (a3 = !t5.startsWith("any-"), "capture" === r2[2].type) {
                              const t6 = r2[1].name, _5 = r2[2].name;
                              w[e2].push((e3) => {
                                const r3 = [], o3 = [];
                                for (const s3 of e3) s3.name === t6 && r3.push(s3.node), s3.name === _5 && o3.push(s3.node);
                                const n3 = (e4, t7, _6) => _6 ? e4.text === t7.text : e4.text !== t7.text;
                                return a3 ? r3.every((e4) => o3.some((t7) => n3(e4, t7, s2))) : r3.some((e4) => o3.some((t7) => n3(e4, t7, s2)));
                              });
                            } else {
                              _4 = r2[1].name;
                              const t6 = r2[2].value, o3 = (e3) => e3.text === t6, n3 = (e3) => e3.text !== t6;
                              w[e2].push((e3) => {
                                const t7 = [];
                                for (const s3 of e3) s3.name === _4 && t7.push(s3.node);
                                const r3 = s2 ? o3 : n3;
                                return a3 ? t7.every(r3) : t7.some(r3);
                              });
                            }
                            break;
                          case "any-not-match?":
                          case "not-match?":
                            s2 = false;
                          case "any-match?":
                          case "match?":
                            if (3 !== r2.length) throw new Error(`Wrong number of arguments to \`#${t5}\` predicate. Expected 2, got ${r2.length - 1}.`);
                            if ("capture" !== r2[1].type) throw new Error(`First argument of \`#${t5}\` predicate must be a capture. Got "${r2[1].value}".`);
                            if ("string" !== r2[2].type) throw new Error(`Second argument of \`#${t5}\` predicate must be a string. Got @${r2[2].value}.`);
                            _4 = r2[1].name;
                            const o2 = new RegExp(r2[2].value);
                            a3 = !t5.startsWith("any-"), w[e2].push((e3) => {
                              const t6 = [];
                              for (const s3 of e3) s3.name === _4 && t6.push(s3.node.text);
                              const r3 = (e4, t7) => t7 ? o2.test(e4) : !o2.test(e4);
                              return 0 === t6.length ? !s2 : a3 ? t6.every((e4) => r3(e4, s2)) : t6.some((e4) => r3(e4, s2));
                            });
                            break;
                          case "set!":
                            if (r2.length < 2 || r2.length > 3) throw new Error(`Wrong number of arguments to \`#set!\` predicate. Expected 1 or 2. Got ${r2.length - 1}.`);
                            if (r2.some((e3) => "string" !== e3.type)) throw new Error('Arguments to `#set!` predicate must be a strings.".');
                            d[e2] || (d[e2] = {}), d[e2][r2[1].value] = r2[2] ? r2[2].value : null;
                            break;
                          case "is?":
                          case "is-not?":
                            if (r2.length < 2 || r2.length > 3) throw new Error(`Wrong number of arguments to \`#${t5}\` predicate. Expected 1 or 2. Got ${r2.length - 1}.`);
                            if (r2.some((e3) => "string" !== e3.type)) throw new Error(`Arguments to \`#${t5}\` predicate must be a strings.".`);
                            const n2 = "is?" === t5 ? u : m;
                            n2[e2] || (n2[e2] = {}), n2[e2][r2[1].value] = r2[2] ? r2[2].value : null;
                            break;
                          case "not-any-of?":
                            s2 = false;
                          case "any-of?":
                            if (r2.length < 2) throw new Error(`Wrong number of arguments to \`#${t5}\` predicate. Expected at least 1. Got ${r2.length - 1}.`);
                            if ("capture" !== r2[1].type) throw new Error(`First argument of \`#${t5}\` predicate must be a capture. Got "${r2[1].value}".`);
                            for (let e3 = 2; e3 < r2.length; e3++) if ("string" !== r2[e3].type) throw new Error(`Arguments to \`#${t5}\` predicate must be a strings.".`);
                            _4 = r2[1].name;
                            const l2 = r2.slice(2).map((e3) => e3.value);
                            w[e2].push((e3) => {
                              const t6 = [];
                              for (const s3 of e3) s3.name === _4 && t6.push(s3.node.text);
                              return 0 === t6.length ? !s2 : t6.every((e4) => l2.includes(e4)) === s2;
                            });
                            break;
                          default:
                            c[e2].push({ operator: t5, operands: r2.slice(1) });
                        }
                        r2.length = 0;
                      }
                    }
                    Object.freeze(d[e2]), Object.freeze(u[e2]), Object.freeze(m[e2]);
                  }
                  return C._free(_), new Query(INTERNAL, s, n, w, c, Object.freeze(d), Object.freeze(u), Object.freeze(m));
                }
                static load(e) {
                  let t;
                  if (e instanceof Uint8Array) t = Promise.resolve(e);
                  else {
                    const _ = e;
                    if ("undefined" != typeof process && process.versions && process.versions.node) {
                      const e2 = __require("fs");
                      t = Promise.resolve(e2.readFileSync(_));
                    } else t = fetch(_).then((e2) => e2.arrayBuffer().then((t2) => {
                      if (e2.ok) return new Uint8Array(t2);
                      {
                        const _2 = new TextDecoder("utf-8").decode(t2);
                        throw new Error(`Language.load failed with status ${e2.status}.

${_2}`);
                      }
                    }));
                  }
                  return t.then((e2) => loadWebAssemblyModule(e2, { loadAsync: true })).then((e2) => {
                    const t2 = Object.keys(e2), _ = t2.find((e3) => LANGUAGE_FUNCTION_REGEX.test(e3) && !e3.includes("external_scanner_"));
                    _ || console.log(`Couldn't find language function in WASM file. Symbols:
${JSON.stringify(t2, null, 2)}`);
                    const s = e2[_]();
                    return new Language(INTERNAL, s);
                  });
                }
              }
              class LookaheadIterable {
                constructor(e, t, _) {
                  assertInternal(e), this[0] = t, this.language = _;
                }
                get currentTypeId() {
                  return C._ts_lookahead_iterator_current_symbol(this[0]);
                }
                get currentType() {
                  return this.language.types[this.currentTypeId] || "ERROR";
                }
                delete() {
                  C._ts_lookahead_iterator_delete(this[0]), this[0] = 0;
                }
                resetState(e) {
                  return C._ts_lookahead_iterator_reset_state(this[0], e);
                }
                reset(e, t) {
                  return !!C._ts_lookahead_iterator_reset(this[0], e[0], t) && (this.language = e, true);
                }
                [Symbol.iterator]() {
                  const e = this;
                  return { next: () => C._ts_lookahead_iterator_next(e[0]) ? { done: false, value: e.currentType } : { done: true, value: "" } };
                }
              }
              class Query {
                constructor(e, t, _, s, r, a, o, n) {
                  assertInternal(e), this[0] = t, this.captureNames = _, this.textPredicates = s, this.predicates = r, this.setProperties = a, this.assertedProperties = o, this.refutedProperties = n, this.exceededMatchLimit = false;
                }
                delete() {
                  C._ts_query_delete(this[0]), this[0] = 0;
                }
                matches(e, { startPosition: t = ZERO_POINT, endPosition: _ = ZERO_POINT, startIndex: s = 0, endIndex: r = 0, matchLimit: a = 4294967295, maxStartDepth: o = 4294967295 } = {}) {
                  if ("number" != typeof a) throw new Error("Arguments must be numbers");
                  marshalNode(e), C._ts_query_matches_wasm(this[0], e.tree[0], t.row, t.column, _.row, _.column, s, r, a, o);
                  const n = getValue(TRANSFER_BUFFER, "i32"), l = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32"), d = getValue(TRANSFER_BUFFER + 2 * SIZE_OF_INT, "i32"), u = new Array(n);
                  this.exceededMatchLimit = Boolean(d);
                  let m = 0, c = l;
                  for (let t2 = 0; t2 < n; t2++) {
                    const t3 = getValue(c, "i32");
                    c += SIZE_OF_INT;
                    const _2 = getValue(c, "i32");
                    c += SIZE_OF_INT;
                    const s2 = new Array(_2);
                    if (c = unmarshalCaptures(this, e.tree, c, s2), this.textPredicates[t3].every((e2) => e2(s2))) {
                      u[m] = { pattern: t3, captures: s2 };
                      const e2 = this.setProperties[t3];
                      e2 && (u[m].setProperties = e2);
                      const _3 = this.assertedProperties[t3];
                      _3 && (u[m].assertedProperties = _3);
                      const r2 = this.refutedProperties[t3];
                      r2 && (u[m].refutedProperties = r2), m++;
                    }
                  }
                  return u.length = m, C._free(l), u;
                }
                captures(e, { startPosition: t = ZERO_POINT, endPosition: _ = ZERO_POINT, startIndex: s = 0, endIndex: r = 0, matchLimit: a = 4294967295, maxStartDepth: o = 4294967295 } = {}) {
                  if ("number" != typeof a) throw new Error("Arguments must be numbers");
                  marshalNode(e), C._ts_query_captures_wasm(this[0], e.tree[0], t.row, t.column, _.row, _.column, s, r, a, o);
                  const n = getValue(TRANSFER_BUFFER, "i32"), l = getValue(TRANSFER_BUFFER + SIZE_OF_INT, "i32"), d = getValue(TRANSFER_BUFFER + 2 * SIZE_OF_INT, "i32"), u = [];
                  this.exceededMatchLimit = Boolean(d);
                  const m = [];
                  let c = l;
                  for (let t2 = 0; t2 < n; t2++) {
                    const t3 = getValue(c, "i32");
                    c += SIZE_OF_INT;
                    const _2 = getValue(c, "i32");
                    c += SIZE_OF_INT;
                    const s2 = getValue(c, "i32");
                    if (c += SIZE_OF_INT, m.length = _2, c = unmarshalCaptures(this, e.tree, c, m), this.textPredicates[t3].every((e2) => e2(m))) {
                      const e2 = m[s2], _3 = this.setProperties[t3];
                      _3 && (e2.setProperties = _3);
                      const r2 = this.assertedProperties[t3];
                      r2 && (e2.assertedProperties = r2);
                      const a2 = this.refutedProperties[t3];
                      a2 && (e2.refutedProperties = a2), u.push(e2);
                    }
                  }
                  return C._free(l), u;
                }
                predicatesForPattern(e) {
                  return this.predicates[e];
                }
                disableCapture(e) {
                  const t = lengthBytesUTF8(e), _ = C._malloc(t + 1);
                  stringToUTF8(e, _, t + 1), C._ts_query_disable_capture(this[0], _, t), C._free(_);
                }
                didExceedMatchLimit() {
                  return this.exceededMatchLimit;
                }
              }
              function getText(e, t, _) {
                const s = _ - t;
                let r = e.textCallback(t, null, _);
                for (t += r.length; t < _; ) {
                  const s2 = e.textCallback(t, null, _);
                  if (!(s2 && s2.length > 0)) break;
                  t += s2.length, r += s2;
                }
                return t > _ && (r = r.slice(0, s)), r;
              }
              function unmarshalCaptures(e, t, _, s) {
                for (let r = 0, a = s.length; r < a; r++) {
                  const a2 = getValue(_, "i32"), o = unmarshalNode(t, _ += SIZE_OF_INT);
                  _ += SIZE_OF_NODE, s[r] = { name: e.captureNames[a2], node: o };
                }
                return _;
              }
              function assertInternal(e) {
                if (e !== INTERNAL) throw new Error("Illegal constructor");
              }
              function isPoint(e) {
                return e && "number" == typeof e.row && "number" == typeof e.column;
              }
              function marshalNode(e) {
                let t = TRANSFER_BUFFER;
                setValue(t, e.id, "i32"), t += SIZE_OF_INT, setValue(t, e.startIndex, "i32"), t += SIZE_OF_INT, setValue(t, e.startPosition.row, "i32"), t += SIZE_OF_INT, setValue(t, e.startPosition.column, "i32"), t += SIZE_OF_INT, setValue(t, e[0], "i32");
              }
              function unmarshalNode(e, t = TRANSFER_BUFFER) {
                const _ = getValue(t, "i32");
                if (0 === _) return null;
                const s = getValue(t += SIZE_OF_INT, "i32"), r = getValue(t += SIZE_OF_INT, "i32"), a = getValue(t += SIZE_OF_INT, "i32"), o = getValue(t += SIZE_OF_INT, "i32"), n = new Node(INTERNAL, e);
                return n.id = _, n.startIndex = s, n.startPosition = { row: r, column: a }, n[0] = o, n;
              }
              function marshalTreeCursor(e, t = TRANSFER_BUFFER) {
                setValue(t + 0 * SIZE_OF_INT, e[0], "i32"), setValue(t + 1 * SIZE_OF_INT, e[1], "i32"), setValue(t + 2 * SIZE_OF_INT, e[2], "i32"), setValue(t + 3 * SIZE_OF_INT, e[3], "i32");
              }
              function unmarshalTreeCursor(e) {
                e[0] = getValue(TRANSFER_BUFFER + 0 * SIZE_OF_INT, "i32"), e[1] = getValue(TRANSFER_BUFFER + 1 * SIZE_OF_INT, "i32"), e[2] = getValue(TRANSFER_BUFFER + 2 * SIZE_OF_INT, "i32"), e[3] = getValue(TRANSFER_BUFFER + 3 * SIZE_OF_INT, "i32");
              }
              function marshalPoint(e, t) {
                setValue(e, t.row, "i32"), setValue(e + SIZE_OF_INT, t.column, "i32");
              }
              function unmarshalPoint(e) {
                return { row: getValue(e, "i32") >>> 0, column: getValue(e + SIZE_OF_INT, "i32") >>> 0 };
              }
              function marshalRange(e, t) {
                marshalPoint(e, t.startPosition), marshalPoint(e += SIZE_OF_POINT, t.endPosition), setValue(e += SIZE_OF_POINT, t.startIndex, "i32"), setValue(e += SIZE_OF_INT, t.endIndex, "i32"), e += SIZE_OF_INT;
              }
              function unmarshalRange(e) {
                const t = {};
                return t.startPosition = unmarshalPoint(e), e += SIZE_OF_POINT, t.endPosition = unmarshalPoint(e), e += SIZE_OF_POINT, t.startIndex = getValue(e, "i32") >>> 0, e += SIZE_OF_INT, t.endIndex = getValue(e, "i32") >>> 0, t;
              }
              function marshalEdit(e) {
                let t = TRANSFER_BUFFER;
                marshalPoint(t, e.startPosition), t += SIZE_OF_POINT, marshalPoint(t, e.oldEndPosition), t += SIZE_OF_POINT, marshalPoint(t, e.newEndPosition), t += SIZE_OF_POINT, setValue(t, e.startIndex, "i32"), t += SIZE_OF_INT, setValue(t, e.oldEndIndex, "i32"), t += SIZE_OF_INT, setValue(t, e.newEndIndex, "i32"), t += SIZE_OF_INT;
              }
              for (const e of Object.getOwnPropertyNames(ParserImpl.prototype)) Object.defineProperty(Parser.prototype, e, { value: ParserImpl.prototype[e], enumerable: false, writable: false });
              Parser.Language = Language, Module.onRuntimeInitialized = () => {
                ParserImpl.init(), resolveInitPromise();
              };
            }));
          }
        }
        return Parser;
      }();
      "object" == typeof exports && (module.exports = TreeSitter);
    }
  });

  // src/verbalize/index.ts
  var import_web_tree_sitter = __toESM(require_tree_sitter());

  // src/verbalize/common.ts
  var OPERATORS = {
    "=": "equals",
    "==": "is equal to",
    "!=": "is not equal to",
    "===": "is identical to",
    "!==": "is not identical to",
    "<": "less than",
    ">": "greater than",
    "<=": "at most",
    ">=": "at least",
    "&&": "and",
    "||": "or",
    "!": "not",
    "??": "or else",
    "??=": "or else equals",
    "?.": "if not null,",
    "?": "then",
    ":": "else",
    "=>": "goes to",
    "+": "plus",
    "-": "minus",
    "*": "times",
    "/": "divided by",
    "%": "mod",
    "++": "plus plus",
    "--": "minus minus",
    "+=": "plus equals",
    "-=": "minus equals",
    "*=": "times equals",
    "/=": "divided equals",
    "&": "bitwise and",
    "|": "bitwise or",
    "^": "xor",
    "~": "bitwise not",
    "<<": "shift left",
    ">>": "shift right",
    ">>>": "unsigned shift right",
    "..": "range",
    "...": "spread",
    "::": "colon colon",
    "->": "arrow",
    ".": "dot",
    "@": "at",
    "#": "hash",
    "$": "dollar"
  };
  var SILENT = /* @__PURE__ */ new Set([";", "{", "}", "(", ")", "[", "]", ",", '"', "'", "`", "\\"]);
  var LITERAL_NAMES = {
    ";": "semicolon",
    "{": "open brace",
    "}": "close brace",
    "(": "open paren",
    ")": "close paren",
    "[": "open bracket",
    "]": "close bracket",
    ",": "comma",
    "<": "less than",
    ">": "greater than",
    '"': "quote",
    "'": "single quote",
    "`": "backtick",
    "\\": "backslash"
  };
  var ACRONYMS = {
    id: "I D",
    ids: "I Ds",
    ct: "C T",
    io: "I O",
    ui: "U I",
    db: "D B",
    url: "U R L",
    uri: "U R I",
    api: "A P I",
    json: "jason",
    http: "H T T P",
    https: "H T T P S",
    html: "H T M L",
    css: "C S S",
    sql: "S Q L",
    xml: "X M L",
    guid: "goo id",
    utc: "U T C",
    hmac: "H mac",
    sha: "shah",
    aead: "A E A D",
    nan: "nan",
    vm: "V M",
    di: "D I",
    ok: "okay",
    args: "args",
    ms: "milliseconds",
    x25519: "X 25519",
    ed25519: "ed 25519"
  };
  function splitIdentifier(id) {
    if (/^_+$/.test(id)) return "discard";
    const stripped = id.replace(/^_+/, "").replace(/_+$/, "");
    if (!stripped) return id;
    let s = stripped.replace(/_+/g, " ");
    s = s.replace(/([a-z0-9])([A-Z])/g, "$1 $2");
    s = s.replace(/([A-Z]+)([A-Z][a-z])/g, "$1 $2");
    s = s.replace(/([a-zA-Z])(\d)/g, "$1 $2");
    s = s.replace(/(\d)([a-zA-Z])/g, "$1 $2");
    return s.split(/\s+/).filter(Boolean).map((w) => {
      const lower = w.toLowerCase();
      if (ACRONYMS[lower]) return ACRONYMS[lower];
      if (/^[A-Z]{2,5}$/.test(w)) return w.split("").join(" ");
      if (/^[A-Z]$/.test(w)) return w;
      return lower;
    }).join(" ");
  }
  function speakStringLiteral(raw, max = 80) {
    let inner = raw.trim();
    inner = inner.replace(/^\$?@?"""?/, "").replace(/"""?$/, "").replace(/^\$?@?"/, "").replace(/"$/, "");
    inner = inner.replace(/^'/, "").replace(/'$/, "").replace(/^`/, "").replace(/`$/, "");
    inner = inner.replace(/\$\{([^}]*)\}/g, (_m, e) => `, ${splitIdentifier(String(e).trim())}, `);
    inner = inner.replace(/\\n/g, " new line ").replace(/\\t/g, " tab ").replace(/\\"/g, '"').replace(/\s+/g, " ").trim();
    if (inner.length === 0) return "empty string";
    if (inner.length > max) inner = inner.slice(0, max) + ", and so on";
    return `string, ${inner},`;
  }
  function speakNumber(raw) {
    let s = raw.replace(/_/g, "").replace(/[fFdDmMlLuU]+$/, "");
    if (/^0x/i.test(s)) return `hex ${s.slice(2).split("").join(" ")}`;
    if (/^0b/i.test(s)) return `binary ${s.slice(2)}`;
    if (s.includes(".")) return s.replace(".", " point ");
    return s;
  }
  function join(parts2, sep = " ") {
    return parts2.filter((p) => typeof p === "string" && p.trim().length > 0).map((p) => p.trim()).join(sep).replace(/\s+,/g, ",").replace(/,\s*,/g, ",").replace(/\s+\./g, ".").replace(/\s{2,}/g, " ").trim();
  }
  function article(noun) {
    return /^[aeiouAEIOU]/.test(noun.trim()) || /^[A-Z]\b/.test(noun.trim()) ? `an ${noun}` : `a ${noun}`;
  }
  function endSentence(s) {
    const t = s.trim();
    if (!t) return t;
    const u = t.replace(/[,\s]+$/, "");
    return (/[.!?]$/.test(u) ? u : u + ".").replace(/\.{2,}$/, ".");
  }
  var Ctx = class {
    constructor(rules, verbosity, source) {
      this.rules = rules;
      this.verbosity = verbosity;
      this.source = source;
    }
    chunks = [];
    pendingPrefix = "";
    text(n) {
      return n.text;
    }
    field(n, name2) {
      return n.childForFieldName(name2);
    }
    /** Speak one node as an inline phrase (no chunk boundary). */
    speak(n) {
      if (!n) return "";
      if (this.rules.comments.has(n.type)) return this.speakComment(n);
      if (this.verbosity === "literal") return n.childCount === 0 ? this.leaf(n) : this.children(n);
      if (this.rules.noise.has(n.type)) return "";
      const handler = this.rules.handlers[n.type];
      if (handler) {
        const out2 = handler(n, this);
        if (typeof out2 === "string") return out2;
        return "";
      }
      if (n.childCount === 0) return this.leaf(n);
      return this.children(n);
    }
    /** Speak all children inline, joined with spaces. */
    children(n, sep = " ") {
      const parts2 = [];
      for (let i2 = 0; i2 < n.childCount; i2++) {
        const c = n.child(i2);
        if (c) parts2.push(this.speak(c));
      }
      return join(parts2, sep);
    }
    /** Speak named children only, joined with a separator. */
    named(n, sep = ", ") {
      const parts2 = [];
      for (let i2 = 0; i2 < n.namedChildCount; i2++) {
        const c = n.namedChild(i2);
        if (c) parts2.push(this.speak(c));
      }
      return join(parts2, sep);
    }
    leaf(n) {
      const t = n.text;
      if (n.type === "identifier" || /identifier$/.test(n.type) || n.type === "name") {
        return splitIdentifier(t);
      }
      if (SILENT.has(t) || SILENT.has(n.type)) {
        return this.verbosity === "literal" ? LITERAL_NAMES[t] ?? "" : "";
      }
      if (OPERATORS[t]) return OPERATORS[t];
      if (/^[A-Za-z_][A-Za-z0-9_]*$/.test(t)) return splitIdentifier(t);
      if (/^\d/.test(t)) return speakNumber(t);
      return t;
    }
    speakComment(n) {
      let t = n.text.trim();
      t = t.replace(/^\/\/\/?\s?/, "").replace(/^\/\*+/, "").replace(/\*+\/$/, "").replace(/^\s*\*\s?/gm, "");
      t = t.replace(/<\/?[a-z]+>/g, "").replace(/\s+/g, " ").trim();
      if (!t) return "";
      return this.verbosity === "skim" ? "" : `comment, ${t}.`;
    }
    /** Emit a chunk boundary. */
    emit(text, n) {
      const prefixed = this.pendingPrefix ? `${this.pendingPrefix} ${text}` : text;
      this.pendingPrefix = "";
      const t = endSentence(prefixed);
      if (!t) return;
      this.chunks.push({ text: t, startLine: n.startPosition.row, endLine: n.endPosition.row, startCol: n.startPosition.column, endCol: n.endPosition.column });
    }
    /** Walk a container: each named child becomes one or more chunks. */
    walk(n) {
      if (!n) return;
      for (let i2 = 0; i2 < n.namedChildCount; i2++) {
        const c = n.namedChild(i2);
        if (!c) continue;
        this.statement(c);
      }
    }
    /** Read one statement or member: containers recurse, everything else is one chunk. */
    statement(n) {
      if (this.rules.comments.has(n.type)) {
        const s2 = this.speakComment(n);
        if (s2) this.emit(s2, n);
        return;
      }
      if (this.verbosity !== "literal" && this.rules.noise.has(n.type)) return;
      if (this.rules.containers.has(n.type)) {
        this.walk(n);
        return;
      }
      if (this.verbosity === "literal") {
        this.literalStatement(n);
        return;
      }
      const handler = this.rules.handlers[n.type];
      if (handler) {
        const out2 = handler(n, this);
        if (typeof out2 === "string" && out2.trim()) this.emit(out2, n);
        return;
      }
      const s = n.childCount === 0 ? this.leaf(n) : this.children(n);
      if (s.trim()) this.emit(s, n);
    }
    /** Literal mode: every token spoken, scopes split around their body. */
    literalStatement(n) {
      const body2 = n.childForFieldName("body");
      if (body2 && this.rules.containers.has(body2.type)) {
        const head = [];
        for (let i2 = 0; i2 < n.childCount; i2++) {
          const ch = n.child(i2);
          if (!ch || ch.id === body2.id) continue;
          head.push(ch.childCount === 0 ? this.leaf(ch) : this.children(ch));
        }
        this.emit(join(head) + ", open brace", n);
        this.walk(body2);
        this.emit("close brace", n);
        return;
      }
      const s = n.childCount === 0 ? this.leaf(n) : this.children(n);
      if (s.trim()) this.emit(s, n);
    }
    /** Header, body, footer for a scope. */
    scope(n, header, body2, footer) {
      this.emit(header + ",", n);
      if (this.verbosity === "skim") {
        if (body2 && this.rules.containers.has(body2.type)) this.walkSkim(body2);
        return;
      }
      if (!body2) return;
      if (this.rules.containers.has(body2.type)) this.walk(body2);
      else this.statement(body2);
      if (footer && this.verbosity === "normal" && body2.endPosition.row - body2.startPosition.row > 3) {
        this.emit(footer, n);
      }
    }
    /** In skim, only nested declarations are read; statements are skipped. */
    walkSkim(n) {
      for (let i2 = 0; i2 < n.namedChildCount; i2++) {
        const c = n.namedChild(i2);
        if (!c) continue;
        if (this.rules.containers.has(c.type)) {
          this.walkSkim(c);
          continue;
        }
        if (this.rules.skimTypes.has(c.type)) this.statement(c);
      }
    }
  };

  // src/verbalize/csharp.ts
  var TYPE_WORDS = {
    int: "int",
    long: "long",
    bool: "bool",
    string: "string",
    void: "void",
    byte: "byte",
    char: "char",
    double: "double",
    float: "float",
    decimal: "decimal",
    object: "object",
    var: "var",
    dynamic: "dynamic"
  };
  function modifiers(n, c) {
    const mods = [];
    for (let i2 = 0; i2 < n.childCount; i2++) {
      const ch = n.child(i2);
      if (ch && ch.type === "modifier") mods.push(ch.text);
    }
    if (c.verbosity === "skim") return mods.filter((m) => m !== "readonly" && m !== "partial").join(" ");
    return mods.join(" ");
  }
  function typeOf(n, c) {
    if (!n) return "";
    switch (n.type) {
      case "predefined_type":
        return TYPE_WORDS[n.text] ?? n.text;
      case "implicit_type":
        return "var";
      case "nullable_type":
        return `nullable ${typeOf(n.namedChild(0), c)}`;
      case "array_type":
        return `array of ${typeOf(c.field(n, "type"), c)}`;
      case "generic_name": {
        const name2 = c.speak(n.namedChild(0));
        const args2 = n.namedChild(1);
        const list = [];
        if (args2) for (let i2 = 0; i2 < args2.namedChildCount; i2++) list.push(typeOf(args2.namedChild(i2), c));
        return `${name2} of ${list.join(" and ")}`;
      }
      case "qualified_name":
        return qualifiedName(n, c);
      case "tuple_type":
        return `tuple of ${c.named(n, " and ")}`;
      case "pointer_type":
        return `pointer to ${typeOf(n.namedChild(0), c)}`;
      default:
        return c.speak(n);
    }
  }
  function parameters(list, c) {
    if (!list || list.namedChildCount === 0) return "taking nothing";
    const parts2 = [];
    for (let i2 = 0; i2 < list.namedChildCount; i2++) {
      const p = list.namedChild(i2);
      if (p.type === "parameter") {
        const t = typeOf(c.field(p, "type"), c);
        const name2 = c.speak(c.field(p, "name"));
        const def = p.namedChildren.find((x) => x.type === "equals_value_clause");
        const mods = p.children.filter((x) => x.type === "parameter_modifier").map((x) => x.text);
        parts2.push(join([mods.join(" "), t, name2, def ? `defaulting to ${c.speak(def.namedChild(0))}` : ""]));
      } else {
        parts2.push(c.speak(p));
      }
    }
    return `taking ${parts2.join(", and ")}`;
  }
  function declName(n, c) {
    return c.speak(c.field(n, "name"));
  }
  function typeDeclaration(kind) {
    return (n, c) => {
      const mods = modifiers(n, c);
      const name2 = declName(n, c);
      const bases = c.field(n, "bases");
      const tparams = c.field(n, "type_parameters");
      const baseText = bases ? `, which is ${bases.namedChildren.map((b) => article(typeOf(b, c))).join(" and ")}` : "";
      const generic = tparams ? ` of ${c.named(tparams, " and ")}` : "";
      const params = c.field(n, "parameters");
      const primary = params ? `, ${parameters(params, c)}` : "";
      const header = join([mods, kind, name2 + generic + primary + baseText]);
      c.scope(n, header, c.field(n, "body"), `end of ${kind} ${name2}`);
    };
  }
  var csharpRules = {
    containers: /* @__PURE__ */ new Set(["compilation_unit", "declaration_list", "block", "enum_member_declaration_list", "switch_body", "global_statement", "preproc_if", "preproc_else"]),
    comments: /* @__PURE__ */ new Set(["comment"]),
    noise: /* @__PURE__ */ new Set(["using_directive", "attribute_list", "preproc_region", "preproc_endregion", "preproc_nullable", "preproc_pragma", "preproc_define"]),
    skimTypes: /* @__PURE__ */ new Set([
      "namespace_declaration",
      "file_scoped_namespace_declaration",
      "class_declaration",
      "record_declaration",
      "record_struct_declaration",
      "interface_declaration",
      "struct_declaration",
      "enum_declaration",
      "method_declaration",
      "constructor_declaration",
      "property_declaration",
      "field_declaration",
      "event_field_declaration",
      "delegate_declaration",
      "operator_declaration"
    ]),
    handlers: {
      namespace_declaration: (n, c) => {
        c.emit(`namespace ${declName(n, c)},`, n);
        c.walk(c.field(n, "body"));
      },
      file_scoped_namespace_declaration: (n, c) => {
        const name2 = c.field(n, "name");
        c.emit(`namespace ${declName(n, c)}.`, n);
        for (const ch of n.namedChildren) {
          if (name2 && ch.id === name2.id) continue;
          if (c.verbosity === "skim") {
            if (c.rules.skimTypes.has(ch.type)) c.statement(ch);
          } else {
            c.statement(ch);
          }
        }
      },
      class_declaration: typeDeclaration("class"),
      record_declaration: typeDeclaration("record"),
      record_struct_declaration: typeDeclaration("record struct"),
      interface_declaration: typeDeclaration("interface"),
      struct_declaration: typeDeclaration("struct"),
      enum_declaration: (n, c) => {
        const body2 = c.field(n, "body");
        const members = body2 ? c.named(body2, ", ") : "";
        c.emit(join([modifiers(n, c), "enum", declName(n, c), "with values", members]), n);
      },
      enum_member_declaration: (n, c) => c.speak(c.field(n, "name")),
      method_declaration: (n, c) => {
        const mods = modifiers(n, c);
        const ret = typeOf(c.field(n, "returns") ?? c.field(n, "type"), c);
        const name2 = declName(n, c);
        const tparams = c.field(n, "type_parameters");
        const generic = tparams ? ` of ${c.named(tparams, " and ")}` : "";
        const params = parameters(c.field(n, "parameters"), c);
        const body2 = c.field(n, "body");
        const header = join([mods, "method", name2 + generic, params, ret === "void" ? "returning nothing" : `returning ${ret}`]);
        if (body2 && body2.type === "arrow_expression_clause") {
          c.emit(join([header, "which returns", c.speak(body2.namedChild(0))]), n);
          return;
        }
        if (!body2) {
          c.emit(header, n);
          return;
        }
        c.scope(n, header, body2, `end of method ${name2}`);
      },
      constructor_declaration: (n, c) => {
        const mods = modifiers(n, c);
        const name2 = declName(n, c);
        const params = parameters(c.field(n, "parameters"), c);
        const init3 = n.namedChildren.find((x) => x.type === "constructor_initializer");
        const chain = init3 ? `, calling ${c.speak(init3)}` : "";
        c.scope(n, join([mods, "constructor for", name2, params + chain]), c.field(n, "body"), `end of constructor`);
      },
      constructor_initializer: (n, c) => join([n.child(1)?.text ?? "base", "with", c.speak(n.namedChildren.find((x) => x.type === "argument_list") ?? null) || "nothing"]),
      property_declaration: (n, c) => {
        const mods = modifiers(n, c);
        const t = typeOf(c.field(n, "type"), c);
        const name2 = declName(n, c);
        const accessors = c.field(n, "accessors");
        const value = c.field(n, "value");
        if (value && value.type === "arrow_expression_clause") {
          return join([mods, "property", name2, "of type", t, "which returns", c.speak(value.namedChild(0))]);
        }
        if (accessors) {
          const acc = accessors.namedChildren.map((a) => a.text.split(/[\s{;]/)[0]).filter(Boolean);
          const hasBody = accessors.namedChildren.some((a) => a.namedChildCount > 0);
          if (hasBody && c.verbosity !== "skim") {
            c.emit(join([mods, "property", name2, "of type", t + ","]), n);
            for (const a of accessors.namedChildren) {
              const kind = a.text.split(/[\s{;]/)[0];
              const body2 = a.namedChildren.find((x) => x.type === "block" || x.type === "arrow_expression_clause");
              if (!body2) {
                c.emit(`${kind},`, a);
                continue;
              }
              if (body2.type === "arrow_expression_clause") c.emit(join([kind, "returns", c.speak(body2.namedChild(0))]), a);
              else {
                c.emit(`${kind},`, a);
                c.walk(body2);
              }
            }
            return;
          }
          return join([mods, "property", name2, "of type", t, `with ${acc.join(" and ")}`, value ? `initialised to ${c.speak(value)}` : ""]);
        }
        return join([mods, "property", name2, "of type", t]);
      },
      field_declaration: (n, c) => {
        const mods = modifiers(n, c);
        const decl = n.namedChildren.find((x) => x.type === "variable_declaration");
        return join([mods, "field", decl ? c.speak(decl) : ""]);
      },
      event_field_declaration: (n, c) => {
        const decl = n.namedChildren.find((x) => x.type === "variable_declaration");
        return join([modifiers(n, c), "event", decl ? c.speak(decl) : ""]);
      },
      variable_declaration: (n, c) => {
        const t = typeOf(c.field(n, "type"), c);
        const decls = n.namedChildren.filter((x) => x.type === "variable_declarator").map((d) => c.speak(d));
        if (t === "var") return decls.join(", and ");
        return decls.map((d) => `${d}, of type ${t}`).join(", and ");
      },
      variable_declarator: (n, c) => {
        const name2 = c.speak(n.namedChild(0));
        const eq = n.namedChildren.find((x) => x.type === "equals_value_clause");
        return eq ? `${name2} equals ${c.speak(eq.namedChild(0))}` : name2;
      },
      local_declaration_statement: (n, c) => {
        const decl = n.namedChildren.find((x) => x.type === "variable_declaration");
        const t = decl ? typeOf(c.field(decl, "type"), c) : "";
        const inner = decl ? c.speak(decl) : c.children(n);
        return t === "var" ? `var ${inner}` : inner;
      },
      expression_statement: (n, c) => c.speak(n.namedChild(0)),
      return_statement: (n, c) => n.namedChildCount ? `return ${c.speak(n.namedChild(0))}` : "return",
      throw_statement: (n, c) => `throw ${c.speak(n.namedChild(0))}`,
      throw_expression: (n, c) => `throw ${c.speak(n.namedChild(0))}`,
      yield_statement: (n, c) => `yield ${c.named(n, " ")}`,
      break_statement: () => "break",
      continue_statement: () => "continue",
      if_statement: (n, c) => {
        const cond = c.speak(c.field(n, "condition"));
        c.emit(`if ${cond},`, n);
        const cons = c.field(n, "consequence");
        if (cons) c.statement(cons);
        const alt = c.field(n, "alternative");
        if (alt) {
          if (alt.type === "if_statement") {
            c.emit("else,", alt);
            c.statement(alt);
          } else {
            c.emit("else,", alt);
            c.statement(alt);
          }
        }
      },
      for_each_statement: (n, c) => {
        const left = c.speak(c.field(n, "left"));
        const right = c.speak(c.field(n, "right"));
        c.scope(n, `for each ${left} in ${right}`, c.field(n, "body"), "end for each");
      },
      for_statement: (n, c) => {
        const init3 = c.speak(c.field(n, "initializer"));
        const cond = c.speak(c.field(n, "condition"));
        const upd = c.speak(c.field(n, "update"));
        c.scope(n, join(["for", init3 ? `starting with ${init3}` : "", cond ? `while ${cond}` : "", upd ? `stepping ${upd}` : ""]), c.field(n, "body"), "end for");
      },
      while_statement: (n, c) => c.scope(n, `while ${c.speak(c.field(n, "condition"))}`, c.field(n, "body"), "end while"),
      do_statement: (n, c) => {
        c.scope(n, "do", c.field(n, "body"));
        c.emit(`while ${c.speak(c.field(n, "condition"))}`, n);
      },
      try_statement: (n, c) => {
        c.emit("try,", n);
        c.walk(c.field(n, "body"));
        for (const ch of n.namedChildren) {
          if (ch.type === "catch_clause") {
            const decl = ch.namedChildren.find((x) => x.type === "catch_declaration");
            const filter = ch.namedChildren.find((x) => x.type === "catch_filter_clause");
            c.emit(join(["catch", decl ? typeOf(c.field(decl, "type"), c) : "", decl && c.field(decl, "name") ? `as ${c.speak(c.field(decl, "name"))}` : "", filter ? `when ${c.speak(filter.namedChild(0))}` : ""]) + ",", ch);
            const body2 = c.field(ch, "body") ?? ch.namedChildren.find((x) => x.type === "block");
            if (body2 && body2.namedChildCount === 0) c.emit("and do nothing.", ch);
            else c.walk(body2);
          } else if (ch.type === "finally_clause") {
            c.emit("finally,", ch);
            c.walk(ch.namedChildren.find((x) => x.type === "block"));
          }
        }
      },
      lock_statement: (n, c) => c.scope(n, `lock on ${c.speak(n.namedChild(0))}`, c.field(n, "body") ?? n.namedChild(1), "end lock"),
      using_statement: (n, c) => {
        const first = n.namedChild(0);
        const body2 = c.field(n, "body") ?? n.namedChild(n.namedChildCount - 1);
        c.scope(n, `using ${c.speak(first)}`, body2 === first ? null : body2, "end using");
      },
      switch_statement: (n, c) => {
        c.emit(`switch on ${c.speak(c.field(n, "value") ?? n.namedChild(0))},`, n);
        const body2 = c.field(n, "body") ?? n.namedChildren.find((x) => x.type === "switch_body");
        if (!body2) return;
        for (const section of body2.namedChildren) {
          const labels = section.namedChildren.filter((x) => /switch_label$/.test(x.type)).map((l) => l.type === "default_switch_label" ? "default" : c.speak(l.namedChild(0)));
          c.emit(`case ${labels.join(", or ")},`, section);
          for (const st of section.namedChildren.filter((x) => !/switch_label$/.test(x.type))) c.statement(st);
        }
      },
      switch_expression: (n, c) => {
        const arms = n.namedChildren.filter((x) => x.type === "switch_expression_arm").map((a) => {
          const pat = c.speak(a.namedChild(0));
          const when = a.namedChildren.find((x) => x.type === "when_clause");
          const expr = a.namedChild(a.namedChildCount - 1);
          return join([`when ${pat}`, when ? `and ${c.speak(when.namedChild(0))}` : "", `then ${c.speak(expr)}`]);
        });
        return `switch on ${c.speak(n.namedChild(0))}, ${arms.join(", ")}`;
      },
      await_expression: (n, c) => `await ${c.speak(n.namedChild(0))}`,
      invocation_expression: (n, c) => {
        const fn = c.speak(c.field(n, "function"));
        const args2 = c.field(n, "arguments");
        const list = args2 ? c.named(args2, ", ") : "";
        return list ? `${fn} of ${list}` : `${fn}`;
      },
      argument: (n, c) => {
        const name2 = c.field(n, "name");
        const mods = n.children.filter((x) => x.type === "ref" || x.type === "out" || x.type === "in").map((x) => x.text);
        const value = n.namedChild(n.namedChildCount - 1);
        return join([name2 ? `${c.speak(name2)} colon` : "", mods.join(" "), c.speak(value)]);
      },
      member_access_expression: (n, c) => `${c.speak(c.field(n, "expression"))} dot ${c.speak(c.field(n, "name"))}`,
      conditional_access_expression: (n, c) => `${c.speak(n.namedChild(0))}, if not null, ${c.speak(n.namedChild(1))}`,
      member_binding_expression: (n, c) => `dot ${c.speak(n.namedChild(0))}`,
      element_access_expression: (n, c) => `${c.speak(c.field(n, "expression"))} at ${c.named(n.namedChild(1), ", ")}`,
      element_binding_expression: (n, c) => `at ${c.named(n, ", ")}`,
      lambda_expression: (n, c) => {
        const params = c.field(n, "parameters") ?? n.namedChild(0);
        const body2 = c.field(n, "body") ?? n.namedChild(n.namedChildCount - 1);
        const p = params ? params.type === "parameter_list" ? c.named(params, " and ") : c.speak(params) : "";
        const isAsync = n.children.some((x) => x.type === "async");
        const bodyText = body2 && body2.type === "block" ? blockInline(body2, c) : c.speak(body2);
        return join([isAsync ? "async" : "", p || "nothing", "goes to", bodyText]);
      },
      object_creation_expression: (n, c) => {
        const t = typeOf(c.field(n, "type"), c);
        const args2 = c.field(n, "arguments");
        const init3 = c.field(n, "initializer");
        return join(["new", t, args2 && args2.namedChildCount ? `of ${c.named(args2, ", ")}` : "", init3 ? `with ${c.named(init3, ", ")}` : ""]);
      },
      implicit_object_creation_expression: (n, c) => {
        const args2 = c.field(n, "arguments");
        const init3 = c.field(n, "initializer");
        return join(["new", args2 && args2.namedChildCount ? `of ${c.named(args2, ", ")}` : "", init3 ? `with ${c.named(init3, ", ")}` : ""]);
      },
      with_expression: (n, c) => `${c.speak(n.namedChild(0))} with ${c.named(n.namedChild(1), ", ")}`,
      initializer_expression: (n, c) => c.named(n, ", "),
      collection_expression: (n, c) => n.namedChildCount ? `a list of ${c.named(n, ", ")}` : "an empty list",
      assignment_expression: (n, c) => {
        const opNode = c.field(n, "operator") ?? n.children.find((x) => x.type === "assignment_operator") ?? null;
        const op = opNode?.text ?? "=";
        const left = c.speak(c.field(n, "left"));
        const right = c.speak(c.field(n, "right"));
        if (op === "=") return `${left} equals ${right}`;
        if (op === "+=") return `add ${right} to ${left}`;
        if (op === "-=") return `subtract ${right} from ${left}`;
        if (op === "??=") return `${left} defaults to ${right}`;
        if (op === "|=") return `${left} or equals ${right}`;
        if (op === "&=") return `${left} and equals ${right}`;
        return `${left} ${opNode ? c.leaf(opNode) : op} ${right}`;
      },
      binary_expression: (n, c) => {
        const op = c.field(n, "operator");
        return join([c.speak(c.field(n, "left")), op ? c.leaf(op) : "", c.speak(c.field(n, "right"))]);
      },
      prefix_unary_expression: (n, c) => {
        const op = n.child(0)?.text ?? "";
        const operand = c.speak(n.namedChild(0));
        if (op === "!") return `not ${operand}`;
        if (op === "-") return `negative ${operand}`;
        if (op === "++") return `increment ${operand}`;
        if (op === "--") return `decrement ${operand}`;
        return join([c.leaf(n.child(0)), operand]);
      },
      postfix_unary_expression: (n, c) => {
        const op = n.child(n.childCount - 1)?.text ?? "";
        const operand = c.speak(n.namedChild(0));
        if (op === "++") return `${operand} plus plus`;
        if (op === "--") return `${operand} minus minus`;
        if (op === "!") return `${operand} not null`;
        return join([operand, op]);
      },
      conditional_expression: (n, c) => `if ${c.speak(c.field(n, "condition"))}, then ${c.speak(c.field(n, "consequence"))}, otherwise ${c.speak(c.field(n, "alternative"))}`,
      is_pattern_expression: (n, c) => `${c.speak(c.field(n, "expression"))} is ${c.speak(c.field(n, "pattern"))}`,
      is_expression: (n, c) => `${c.speak(n.namedChild(0))} is ${typeOf(n.namedChild(1), c)}`,
      as_expression: (n, c) => `${c.speak(n.namedChild(0))} as ${typeOf(n.namedChild(1), c)}`,
      cast_expression: (n, c) => `${c.speak(c.field(n, "value"))} cast to ${typeOf(c.field(n, "type"), c)}`,
      parenthesized_expression: (n, c) => c.speak(n.namedChild(0)),
      parenthesized_pattern: (n, c) => c.speak(n.namedChild(0)),
      negated_pattern: (n, c) => `not ${c.speak(n.namedChild(0))}`,
      and_pattern: (n, c) => `${c.speak(n.namedChild(0))} and ${c.speak(n.namedChild(1))}`,
      or_pattern: (n, c) => `${c.speak(n.namedChild(0))} or ${c.speak(n.namedChild(1))}`,
      relational_pattern: (n, c) => join([c.leaf(n.child(0)), c.speak(n.namedChild(0))]),
      declaration_pattern: (n, c) => join([typeOf(c.field(n, "type"), c), c.field(n, "name") ? `named ${c.speak(c.field(n, "name"))}` : ""]),
      var_pattern: (n, c) => `var ${c.named(n, " ")}`,
      property_pattern_clause: (n, c) => n.namedChildCount ? `with ${c.named(n, " and ")}` : "anything",
      recursive_pattern: (n, c) => c.children(n),
      type_pattern: (n, c) => typeOf(n.namedChild(0), c),
      constant_pattern: (n, c) => c.speak(n.namedChild(0)),
      discard: () => "anything",
      default_expression: () => "default",
      typeof_expression: (n, c) => `type of ${typeOf(n.namedChild(0), c)}`,
      sizeof_expression: (n, c) => `size of ${typeOf(n.namedChild(0), c)}`,
      tuple_expression: (n, c) => `tuple of ${c.named(n, " and ")}`,
      range_expression: (n, c) => n.namedChildCount === 2 ? `${c.speak(n.namedChild(0))} up to ${c.speak(n.namedChild(1))}` : n.namedChildCount === 1 ? n.text.startsWith("..") ? `up to ${c.speak(n.namedChild(0))}` : `from ${c.speak(n.namedChild(0))}` : "everything",
      interpolated_string_expression: (n, c) => {
        const parts2 = n.namedChildren.map((p) => p.type === "interpolation" ? `, ${c.speak(p.namedChild(0))}, ` : p.text);
        return speakStringLiteral(`"${parts2.join("")}"`);
      },
      string_literal: (n) => speakStringLiteral(n.text),
      verbatim_string_literal: (n) => speakStringLiteral(n.text),
      raw_string_literal: (n) => speakStringLiteral(n.text),
      character_literal: (n) => `the character ${n.text.replace(/'/g, "")}`,
      integer_literal: (n) => speakNumber(n.text),
      real_literal: (n) => speakNumber(n.text),
      boolean_literal: (n) => n.text,
      null_literal: () => "null",
      this_expression: () => "this",
      base_expression: () => "base",
      generic_name: (n, c) => typeOf(n, c),
      nullable_type: (n, c) => typeOf(n, c),
      array_type: (n, c) => typeOf(n, c),
      predefined_type: (n, c) => typeOf(n, c),
      qualified_name: (n, c) => qualifiedName(n, c),
      identifier: (n) => splitIdentifier(n.text),
      modifier: (n) => n.text,
      arrow_expression_clause: (n, c) => `returns ${c.speak(n.namedChild(0))}`,
      equals_value_clause: (n, c) => `equals ${c.speak(n.namedChild(0))}`,
      type_argument_list: (n, c) => c.named(n, " and "),
      argument_list: (n, c) => c.named(n, ", "),
      parameter_list: (n, c) => parameters(n, c),
      global_statement: (n, c) => c.speak(n.namedChild(0)),
      block: (n, c) => blockInline(n, c),
      checked_expression: (n, c) => `checked ${c.speak(n.namedChild(0))}`,
      anonymous_object_creation_expression: (n, c) => `new object with ${c.named(n, ", ")}`,
      query_expression: (n, c) => c.named(n, " ")
    }
  };
  function qualifiedName(n, c) {
    return n.namedChildren.map((part) => part.type === "qualified_name" ? qualifiedName(part, c) : typeOf(part, c)).join(" dot ");
  }
  function blockInline(b, c) {
    if (b.namedChildCount === 0) return "do nothing";
    const inner = new Ctx(c.rules, c.verbosity, c.source);
    inner.walk(b);
    return inner.chunks.map((ch) => ch.text).join(" ");
  }

  // src/verbalize/typescript.ts
  function typeOf2(n, c) {
    if (!n) return "";
    switch (n.type) {
      case "type_annotation":
        return typeOf2(n.namedChild(0), c);
      case "predefined_type":
        return n.text;
      case "type_identifier":
        return splitIdentifier(n.text);
      case "nested_type_identifier":
        return c.children(n, " ");
      case "generic_type": {
        const name2 = typeOf2(c.field(n, "name"), c);
        const args2 = c.field(n, "type_arguments");
        const list = [];
        if (args2) for (let i2 = 0; i2 < args2.namedChildCount; i2++) list.push(typeOf2(args2.namedChild(i2), c));
        return `${name2} of ${list.join(" and ")}`;
      }
      case "union_type":
        return n.namedChildren.map((x) => typeOf2(x, c)).join(" or ");
      case "intersection_type":
        return n.namedChildren.map((x) => typeOf2(x, c)).join(" and ");
      case "array_type":
        return `array of ${typeOf2(n.namedChild(0), c)}`;
      case "readonly_type":
        return `read only ${typeOf2(n.namedChild(0), c)}`;
      case "literal_type":
        return c.speak(n.namedChild(0));
      case "tuple_type":
        return `tuple of ${n.namedChildren.map((x) => typeOf2(x, c)).join(" and ")}`;
      case "function_type":
        return `function ${parameters2(c.field(n, "parameters"), c)} returning ${typeOf2(c.field(n, "return_type"), c)}`;
      case "object_type":
        return n.namedChildCount ? `object with ${c.named(n, ", ")}` : "empty object";
      case "parenthesized_type":
        return typeOf2(n.namedChild(0), c);
      case "type_predicate":
        return c.children(n, " ");
      case "index_type_query":
        return `key of ${typeOf2(n.namedChild(0), c)}`;
      case "lookup_type":
        return `${typeOf2(n.namedChild(0), c)} at ${typeOf2(n.namedChild(1), c)}`;
      default:
        return c.speak(n);
    }
  }
  function parameters2(list, c) {
    if (!list || list.namedChildCount === 0) return "taking nothing";
    const parts2 = [];
    for (const p of list.namedChildren) {
      const pattern = c.field(p, "pattern") ?? p.namedChild(0);
      const t = c.field(p, "type");
      const value = c.field(p, "value");
      const optional = p.type === "optional_parameter";
      const rest = pattern?.type === "rest_pattern";
      const name2 = pattern ? rest ? `the rest as ${c.speak(pattern.namedChild(0))}` : c.speak(pattern) : c.speak(p);
      parts2.push(join([name2, optional ? "optionally" : "", t ? `of type ${typeOf2(t, c)}` : "", value ? `defaulting to ${c.speak(value)}` : ""]));
    }
    return `taking ${parts2.join(", and ")}`;
  }
  function modifiers2(n) {
    const mods = [];
    for (const ch of n.children) {
      if (ch.type === "accessibility_modifier" || ch.type === "override_modifier" || ["static", "async", "readonly", "abstract", "declare", "export", "default"].includes(ch.type)) {
        mods.push(ch.text);
      }
    }
    return mods.join(" ");
  }
  function functionLike(kind) {
    return (n, c) => {
      const name2 = c.speak(c.field(n, "name"));
      const params = parameters2(c.field(n, "parameters"), c);
      const ret = c.field(n, "return_type");
      const isAsync = n.children.some((x) => x.type === "async");
      const header = join([modifiers2(n), isAsync && !modifiers2(n).includes("async") ? "async" : "", kind, name2, params, ret ? `returning ${typeOf2(ret, c)}` : ""]);
      c.scope(n, header, c.field(n, "body"), `end of ${kind} ${name2}`);
    };
  }
  var typescriptRules = {
    containers: /* @__PURE__ */ new Set(["program", "statement_block", "class_body", "switch_body", "else_clause"]),
    comments: /* @__PURE__ */ new Set(["comment"]),
    noise: /* @__PURE__ */ new Set(["import_statement", "decorator", "hash_bang_line"]),
    skimTypes: /* @__PURE__ */ new Set([
      "function_declaration",
      "generator_function_declaration",
      "class_declaration",
      "abstract_class_declaration",
      "method_definition",
      "abstract_method_signature",
      "public_field_definition",
      "interface_declaration",
      "type_alias_declaration",
      "enum_declaration",
      "lexical_declaration",
      "variable_declaration",
      "export_statement",
      "method_signature",
      "property_signature"
    ]),
    handlers: {
      export_statement: (n, c) => {
        const decl = c.field(n, "declaration") ?? n.namedChild(n.namedChildCount - 1);
        if (decl && !["export_clause", "string"].includes(decl.type)) {
          c.pendingPrefix = n.children.some((x) => x.type === "default") ? "export default" : "export";
          c.statement(decl);
          c.pendingPrefix = "";
          return;
        }
        c.emit(`export ${c.named(n, ", ")}`, n);
      },
      function_declaration: functionLike("function"),
      generator_function_declaration: functionLike("generator function"),
      method_definition: functionLike("method"),
      method_signature: (n, c) => join([modifiers2(n), "method", c.speak(c.field(n, "name")), parameters2(c.field(n, "parameters"), c), c.field(n, "return_type") ? `returning ${typeOf2(c.field(n, "return_type"), c)}` : ""]),
      abstract_method_signature: (n, c) => join(["abstract method", c.speak(c.field(n, "name")), parameters2(c.field(n, "parameters"), c)]),
      class_declaration: (n, c) => {
        const name2 = c.speak(c.field(n, "name"));
        const heritage = n.namedChildren.find((x) => x.type === "class_heritage");
        const her = heritage ? heritage.namedChildren.map((h) => h.type === "extends_clause" ? `extending ${c.named(h, " and ")}` : `implementing ${c.named(h, " and ")}`).join(", ") : "";
        c.scope(n, join([modifiers2(n), "class", name2, her]), c.field(n, "body"), `end of class ${name2}`);
      },
      abstract_class_declaration: (n, c) => {
        const name2 = c.speak(c.field(n, "name"));
        c.scope(n, join(["abstract class", name2]), c.field(n, "body"), `end of class ${name2}`);
      },
      interface_declaration: (n, c) => {
        const name2 = c.speak(c.field(n, "name"));
        const body2 = c.field(n, "body");
        c.emit(join(["interface", name2, "with"]) + ",", n);
        if (body2) for (const m of body2.namedChildren) c.statement(m);
      },
      property_signature: (n, c) => join([modifiers2(n), c.speak(c.field(n, "name")), n.children.some((x) => x.type === "?") ? "optional" : "", c.field(n, "type") ? `of type ${typeOf2(c.field(n, "type"), c)}` : ""]),
      public_field_definition: (n, c) => {
        const t = c.field(n, "type");
        const v = c.field(n, "value");
        return join([modifiers2(n), "field", c.speak(c.field(n, "name")), t ? `of type ${typeOf2(t, c)}` : "", v ? `equals ${c.speak(v)}` : ""]);
      },
      type_alias_declaration: (n, c) => join(["type", c.speak(c.field(n, "name")), "is", typeOf2(c.field(n, "value"), c)]),
      enum_declaration: (n, c) => {
        const body2 = c.field(n, "body");
        return join(["enum", c.speak(c.field(n, "name")), "with values", body2 ? c.named(body2, ", ") : ""]);
      },
      enum_assignment: (n, c) => `${c.speak(c.field(n, "name"))} equals ${c.speak(c.field(n, "value"))}`,
      lexical_declaration: (n, c) => {
        const kind = n.child(0)?.text ?? "let";
        return `${kind} ${n.namedChildren.filter((x) => x.type === "variable_declarator").map((d) => c.speak(d)).join(", and ")}`;
      },
      variable_declaration: (n, c) => `var ${n.namedChildren.filter((x) => x.type === "variable_declarator").map((d) => c.speak(d)).join(", and ")}`,
      variable_declarator: (n, c) => {
        const name2 = c.speak(c.field(n, "name"));
        const t = c.field(n, "type");
        const v = c.field(n, "value");
        return join([name2, t ? `of type ${typeOf2(t, c)}` : "", v ? `equals ${c.speak(v)}` : ""]);
      },
      expression_statement: (n, c) => c.speak(n.namedChild(0)),
      return_statement: (n, c) => n.namedChildCount ? `return ${c.speak(n.namedChild(0))}` : "return",
      throw_statement: (n, c) => `throw ${c.speak(n.namedChild(0))}`,
      break_statement: () => "break",
      continue_statement: () => "continue",
      empty_statement: () => "",
      if_statement: (n, c) => {
        c.emit(`if ${c.speak(c.field(n, "condition"))},`, n);
        const cons = c.field(n, "consequence");
        if (cons) c.statement(cons);
        const alt = c.field(n, "alternative");
        if (alt) {
          c.emit("else,", alt);
          c.walk(alt);
        }
      },
      for_statement: (n, c) => {
        const init3 = c.speak(c.field(n, "initializer"));
        const cond = c.speak(c.field(n, "condition"));
        const inc = c.speak(c.field(n, "increment"));
        c.scope(n, join(["for", init3 ? `starting with ${init3}` : "", cond ? `while ${cond}` : "", inc ? `stepping ${inc}` : ""]), c.field(n, "body"), "end for");
      },
      for_in_statement: (n, c) => {
        const kind = n.children.some((x) => x.type === "of") ? "of" : "in";
        const left = c.speak(c.field(n, "left"));
        const right = c.speak(c.field(n, "right"));
        c.scope(n, `for each ${left} ${kind} ${right}`, c.field(n, "body"), "end for each");
      },
      while_statement: (n, c) => c.scope(n, `while ${c.speak(c.field(n, "condition"))}`, c.field(n, "body"), "end while"),
      do_statement: (n, c) => {
        c.scope(n, "do", c.field(n, "body"));
        c.emit(`while ${c.speak(c.field(n, "condition"))}`, n);
      },
      try_statement: (n, c) => {
        c.emit("try,", n);
        c.walk(c.field(n, "body"));
        const handler = c.field(n, "handler");
        if (handler) {
          const param = c.field(handler, "parameter");
          c.emit(join(["catch", param ? `as ${c.speak(param)}` : ""]) + ",", handler);
          const body2 = c.field(handler, "body");
          if (body2 && body2.namedChildCount === 0) c.emit("and do nothing.", handler);
          else c.walk(body2);
        }
        const fin = c.field(n, "finalizer");
        if (fin) {
          c.emit("finally,", fin);
          c.walk(c.field(fin, "body"));
        }
      },
      switch_statement: (n, c) => {
        c.emit(`switch on ${c.speak(c.field(n, "value"))},`, n);
        const body2 = c.field(n, "body");
        if (!body2) return;
        for (const sec of body2.namedChildren) {
          if (sec.type === "switch_case") c.emit(`case ${c.speak(c.field(sec, "value"))},`, sec);
          else c.emit("default,", sec);
          for (const st of sec.namedChildren) {
            if (sec.type === "switch_case" && st === c.field(sec, "value")) continue;
            c.statement(st);
          }
        }
      },
      parenthesized_expression: (n, c) => c.speak(n.namedChild(0)),
      await_expression: (n, c) => `await ${c.speak(n.namedChild(0))}`,
      call_expression: (n, c) => {
        const fn = c.speak(c.field(n, "function"));
        const args2 = c.field(n, "arguments");
        if (args2 && args2.type === "template_string") return `${fn} tagged ${c.speak(args2)}`;
        const list = args2 ? c.named(args2, ", ") : "";
        return list ? `${fn} of ${list}` : fn;
      },
      new_expression: (n, c) => {
        const args2 = c.field(n, "arguments");
        const list = args2 ? c.named(args2, ", ") : "";
        return join(["new", c.speak(c.field(n, "constructor")), list ? `of ${list}` : ""]);
      },
      member_expression: (n, c) => {
        const optional = n.children.some((x) => x.type === "optional_chain");
        return `${c.speak(c.field(n, "object"))}${optional ? ", if not null," : ""} dot ${c.speak(c.field(n, "property"))}`;
      },
      subscript_expression: (n, c) => `${c.speak(c.field(n, "object"))} at ${c.speak(c.field(n, "index"))}`,
      non_null_expression: (n, c) => `${c.speak(n.namedChild(0))} not null`,
      as_expression: (n, c) => `${c.speak(n.namedChild(0))} as ${typeOf2(n.namedChild(1), c)}`,
      satisfies_expression: (n, c) => `${c.speak(n.namedChild(0))} satisfies ${typeOf2(n.namedChild(1), c)}`,
      type_assertion: (n, c) => c.speak(n.namedChild(n.namedChildCount - 1)),
      assignment_expression: (n, c) => `${c.speak(c.field(n, "left"))} equals ${c.speak(c.field(n, "right"))}`,
      augmented_assignment_expression: (n, c) => {
        const op = c.field(n, "operator")?.text ?? "";
        const left = c.speak(c.field(n, "left"));
        const right = c.speak(c.field(n, "right"));
        if (op === "+=") return `add ${right} to ${left}`;
        if (op === "-=") return `subtract ${right} from ${left}`;
        if (op === "??=") return `${left} defaults to ${right}`;
        if (op === "||=") return `${left} or equals ${right}`;
        return `${left} ${c.leaf(c.field(n, "operator"))} ${right}`;
      },
      binary_expression: (n, c) => {
        const op = c.field(n, "operator");
        const opText = op?.text;
        if (opText === "instanceof") return `${c.speak(c.field(n, "left"))} is an instance of ${c.speak(c.field(n, "right"))}`;
        if (opText === "in") return `${c.speak(c.field(n, "left"))} in ${c.speak(c.field(n, "right"))}`;
        return join([c.speak(c.field(n, "left")), op ? c.leaf(op) : "", c.speak(c.field(n, "right"))]);
      },
      unary_expression: (n, c) => {
        const op = c.field(n, "operator")?.text ?? "";
        const arg = c.speak(c.field(n, "argument"));
        if (op === "!") return `not ${arg}`;
        if (op === "-") return `negative ${arg}`;
        if (op === "typeof") return `type of ${arg}`;
        if (op === "void") return `void ${arg}`;
        if (op === "delete") return `delete ${arg}`;
        return join([c.leaf(c.field(n, "operator")), arg]);
      },
      update_expression: (n, c) => {
        const op = c.field(n, "operator")?.text ?? "";
        const arg = c.speak(c.field(n, "argument"));
        return op === "++" ? `${arg} plus plus` : `${arg} minus minus`;
      },
      ternary_expression: (n, c) => `if ${c.speak(c.field(n, "condition"))}, then ${c.speak(c.field(n, "consequence"))}, otherwise ${c.speak(c.field(n, "alternative"))}`,
      arrow_function: (n, c) => {
        const params = c.field(n, "parameters") ?? c.field(n, "parameter");
        const body2 = c.field(n, "body");
        const p = params ? params.type === "formal_parameters" ? params.namedChildCount ? params.namedChildren.map((x) => c.speak(c.field(x, "pattern") ?? x.namedChild(0) ?? x)).join(" and ") : "nothing" : c.speak(params) : "nothing";
        const isAsync = n.children.some((x) => x.type === "async");
        const bodyText = body2 && body2.type === "statement_block" ? blockInline2(body2, c) : c.speak(body2);
        return join([isAsync ? "async" : "", p, "goes to", bodyText]);
      },
      function_expression: (n, c) => {
        const body2 = c.field(n, "body");
        return join(["function", parameters2(c.field(n, "parameters"), c), "that", body2 ? blockInline2(body2, c) : ""]);
      },
      object: (n, c) => n.namedChildCount ? `object with ${c.named(n, ", ")}` : "empty object",
      object_pattern: (n, c) => `destructure ${c.named(n, ", ")}`,
      array_pattern: (n, c) => `destructure array ${c.named(n, ", ")}`,
      pair: (n, c) => `${c.speak(c.field(n, "key"))} being ${c.speak(c.field(n, "value"))}`,
      pair_pattern: (n, c) => `${c.speak(c.field(n, "key"))} as ${c.speak(c.field(n, "value"))}`,
      shorthand_property_identifier: (n) => splitIdentifier(n.text),
      shorthand_property_identifier_pattern: (n) => splitIdentifier(n.text),
      spread_element: (n, c) => `spread of ${c.speak(n.namedChild(0))}`,
      rest_pattern: (n, c) => `the rest as ${c.speak(n.namedChild(0))}`,
      array: (n, c) => n.namedChildCount ? `a list of ${c.named(n, ", ")}` : "an empty list",
      template_string: (n) => speakStringLiteral(n.text),
      string: (n) => speakStringLiteral(n.text),
      number: (n) => speakNumber(n.text),
      regex: (n) => `regex ${n.text.replace(/^\/|\/[a-z]*$/g, "").split("").join(" ")}`,
      true: () => "true",
      false: () => "false",
      null: () => "null",
      undefined: () => "undefined",
      this: () => "this",
      super: () => "super",
      identifier: (n) => splitIdentifier(n.text),
      property_identifier: (n) => splitIdentifier(n.text),
      type_identifier: (n) => splitIdentifier(n.text),
      type_annotation: (n, c) => typeOf2(n, c),
      predefined_type: (n) => n.text,
      generic_type: (n, c) => typeOf2(n, c),
      union_type: (n, c) => typeOf2(n, c),
      array_type: (n, c) => typeOf2(n, c),
      arguments: (n, c) => c.named(n, ", "),
      formal_parameters: (n, c) => parameters2(n, c),
      statement_block: (n, c) => blockInline2(n, c),
      yield_expression: (n, c) => `yield ${c.speak(n.namedChild(0))}`,
      sequence_expression: (n, c) => c.named(n, ", then "),
      labeled_statement: (n, c) => `${c.speak(c.field(n, "label"))} label, ${c.speak(c.field(n, "body"))}`,
      debugger_statement: () => "debugger"
    }
  };
  function blockInline2(b, c) {
    if (b.namedChildCount === 0) return "do nothing";
    const inner = new Ctx(c.rules, c.verbosity, c.source);
    inner.walk(b);
    return inner.chunks.map((ch) => ch.text).join(" ");
  }

  // src/verbalize/markdown.ts
  function inlinePlain(s) {
    let t = s;
    t = t.replace(/\[\[([^\]]+)\]\]/g, "$1");
    t = t.replace(/!\[([^\]]*)\]\([^)]*\)/g, "$1");
    t = t.replace(/\[([^\]]+)\]\([^)]*\)/g, "$1");
    t = t.replace(/`([^`]*)`/g, "$1");
    t = t.replace(/\*\*([^*]+)\*\*/g, "$1");
    t = t.replace(/__([^_]+)__/g, "$1");
    t = t.replace(/(^|\s)\*([^*\s][^*]*)\*(?=\s|$|[.,;:])/g, "$1$2");
    t = t.replace(/(^|\s)_([^_\s][^_]*)_(?=\s|$|[.,;:])/g, "$1$2");
    t = t.replace(/<\/?[a-zA-Z][^>]*>/g, "");
    t = t.replace(/\*\*/g, "").replace(/~~/g, "");
    return t.replace(/[ \t]+/g, " ").trim();
  }
  function endSentence2(t) {
    const u = t.trim().replace(/[,\s]+$/, "");
    if (!u) return "";
    return /[.!?:]$/.test(u) ? u : u + ".";
  }
  function isTableRow(line) {
    const t = line.trim();
    return t.startsWith("|") && t.length > 2 && t.indexOf("|", 1) > 0;
  }
  function isTableSeparator(line) {
    return /^\s*\|?\s*:?-{2,}:?\s*(\|\s*:?-{2,}:?\s*)*\|?\s*$/.test(line);
  }
  function splitRow(line) {
    const t = line.trim().replace(/^\|/, "").replace(/\|$/, "");
    return t.split(/(?<!\\)\|/).map((c) => inlinePlain(c.replace(/\\\|/g, "|")));
  }
  var CODE_LANGS = /* @__PURE__ */ new Set(["cs", "csharp", "c#", "ts", "typescript", "tsx", "js", "javascript", "jsx", "json", "jsonc", "xml", "html", "razor", "cshtml", "css", "scss", "yaml", "yml", "toml", "ini", "sh", "bash", "zsh", "shell", "powershell", "ps1", "pwsh", "cmd", "bat", "python", "py", "sql", "go", "rust", "rs", "java", "kotlin", "kt", "swift", "c", "cpp", "h", "hpp", "diff", "patch", "dockerfile", "makefile", "gradle", "proto", "graphql", "regex", "mermaid"]);
  function segmentsOf(line) {
    const out2 = [];
    const re = /[^ \t]+(?: [^ \t]+)*/g;
    let m;
    while ((m = re.exec(line)) !== null) out2.push({ start: m.index, text: m[0] });
    return out2;
  }
  function columnTable(lines, from, to) {
    const rows = [];
    for (let k = from; k <= to; k++) {
      const segs = segmentsOf(lines[k]);
      if (segs.length > 0) rows.push({ index: k, segs });
    }
    if (rows.length < 2) return void 0;
    const starts = [];
    for (const r of rows) for (let j = 1; j < r.segs.length; j++) starts.push(r.segs[j].start);
    starts.sort((a, b) => a - b);
    const interior = [];
    for (let k = 0; k < starts.length; ) {
      let e = k;
      while (e + 1 < starts.length && starts[e + 1] - starts[k] <= 2) e++;
      if (e - k + 1 >= 2) interior.push(starts[k]);
      k = e + 1;
    }
    if (interior.length === 0) return void 0;
    const multi = rows.filter((r) => r.segs.length >= 2).length;
    if (multi * 2 < rows.length) return void 0;
    const anchors = [0, ...interior];
    const colOf = (start2) => {
      let c = 0;
      for (let a = 0; a < anchors.length; a++) if (anchors[a] <= start2) c = a;
      return c;
    };
    const out2 = [];
    let cur;
    for (const r of rows) {
      const continuation = r.segs[0].start > 0 && cur !== void 0;
      if (!continuation) {
        cur = { cells: new Array(anchors.length).fill(""), start: r.index, end: r.index };
        out2.push(cur);
      }
      r.segs.forEach((seg, j) => {
        const floor = continuation ? 0 : j;
        const c = Math.min(anchors.length - 1, Math.max(floor, colOf(seg.start)));
        cur.cells[c] = cur.cells[c] ? `${cur.cells[c]} ${seg.text}` : seg.text;
      });
      cur.end = r.index;
    }
    return out2;
  }
  function isBlockStart(line) {
    const t = line.trim();
    return !t || isTableRow(line) || /^(```|~~~)/.test(t) || /^#{1,6}\s/.test(t) || /^([-*+]|\d+[.)])\s+/.test(t) || /^>/.test(t) || /^(---|\*\*\*|___)\s*$/.test(t);
  }
  function verbalizeMarkdown(source) {
    const chunks = [];
    const lines = source.split(/\r?\n/);
    const push = (text, start2, end) => {
      const t = endSentence2(text);
      if (t) chunks.push({ text: t, startLine: start2, endLine: end, startCol: 0, endCol: (lines[end] ?? "").length });
    };
    let i2 = 0;
    let para = [];
    let paraStart = 0;
    const flushPara = (end) => {
      if (para.length === 0) return;
      push(inlinePlain(para.join(" ")), paraStart, end);
      para = [];
    };
    while (i2 < lines.length) {
      const line = lines[i2];
      const trimmed = line.trim();
      if (/^(```|~~~)/.test(trimmed)) {
        flushPara(i2 - 1);
        const fenceStart = i2;
        const lang = trimmed.replace(/^(```|~~~)/, "").trim();
        i2++;
        const bodyStart = i2;
        while (i2 < lines.length && !/^(```|~~~)/.test(lines[i2].trim())) i2++;
        const bodyEnd = i2 - 1;
        if (lang) push(`${lang} block`, fenceStart, fenceStart);
        const table = CODE_LANGS.has(lang.toLowerCase()) ? void 0 : columnTable(lines, bodyStart, bodyEnd);
        if (table) {
          for (const row of table) push(row.cells.filter(Boolean).join(". "), row.start, row.end);
        } else {
          for (let k = bodyStart; k <= bodyEnd; k++) {
            const raw = lines[k];
            if (!raw.trim()) continue;
            const spoken = raw.trim().replace(/[ ]{2,}/g, ", ").replace(/\t+/g, ", ");
            push(spoken, k, k);
          }
        }
        i2++;
        continue;
      }
      if (!trimmed) {
        flushPara(i2 - 1);
        i2++;
        continue;
      }
      if (isTableRow(line)) {
        flushPara(i2 - 1);
        const header = splitRow(line);
        const headerLine = i2;
        i2++;
        if (i2 < lines.length && isTableSeparator(lines[i2])) i2++;
        const hasHeader = header.some((h) => h.length > 0);
        if (hasHeader) push(`table with columns ${header.filter(Boolean).join(", ")}`, headerLine, headerLine);
        while (i2 < lines.length && isTableRow(lines[i2])) {
          const cells = splitRow(lines[i2]);
          const rowStart = i2;
          i2++;
          while (i2 < lines.length && !isBlockStart(lines[i2])) {
            let last = cells.length - 1;
            while (last > 0 && !cells[last]) last--;
            cells[last] = `${cells[last]} ${inlinePlain(lines[i2].replace(/\|\s*$/, ""))}`.trim();
            i2++;
          }
          const parts2 = cells.map((c, idx) => {
            const h = header[idx] ?? "";
            if (!c) return "";
            return hasHeader && h ? `${h}: ${c}` : c;
          }).filter(Boolean);
          push(parts2.join(". "), rowStart, i2 - 1);
        }
        continue;
      }
      const heading = /^(#{1,6})\s+(.*)$/.exec(trimmed);
      if (heading) {
        flushPara(i2 - 1);
        push(`heading, ${inlinePlain(heading[2])}`, i2, i2);
        i2++;
        continue;
      }
      const field = /^\*\*([^*]+?):?\*\*:?\s*(.*)$/.exec(trimmed);
      if (field) {
        flushPara(i2 - 1);
        push(`${field[1].trim()}: ${inlinePlain(field[2])}`, i2, i2);
        i2++;
        continue;
      }
      const item = /^([-*+]|\d+[.)])\s+(.*)$/.exec(trimmed);
      if (item) {
        flushPara(i2 - 1);
        const start2 = i2;
        let text = item[2];
        i2++;
        while (i2 < lines.length && lines[i2].trim() && /^\s{2,}/.test(lines[i2]) && !/^\s*([-*+]|\d+[.)])\s+/.test(lines[i2]) && !isTableRow(lines[i2]) && !/^\s*(```|~~~)/.test(lines[i2])) {
          text += " " + lines[i2].trim();
          i2++;
        }
        push(inlinePlain(text), start2, i2 - 1);
        continue;
      }
      if (/^(---|\*\*\*|___)\s*$/.test(trimmed)) {
        flushPara(i2 - 1);
        i2++;
        continue;
      }
      const quote = /^>\s?(.*)$/.exec(trimmed);
      if (quote) {
        flushPara(i2 - 1);
        push(`quote, ${inlinePlain(quote[1])}`, i2, i2);
        i2++;
        continue;
      }
      if (para.length === 0) paraStart = i2;
      para.push(trimmed);
      i2++;
    }
    flushPara(lines.length - 1);
    return chunks;
  }

  // src/verbalize/index.ts
  var initialised = null;
  var languages = /* @__PURE__ */ new Map();
  var GRAMMAR_FILES = {
    csharp: "tree-sitter-c_sharp.wasm",
    typescript: "tree-sitter-typescript.wasm",
    typescriptreact: "tree-sitter-tsx.wasm",
    javascript: "tree-sitter-typescript.wasm",
    javascriptreact: "tree-sitter-tsx.wasm"
  };
  function joinDir(dir, file) {
    return dir.replace(/[\\/]+$/, "") + "/" + file;
  }
  function supportedLanguage(languageId) {
    return languageId in GRAMMAR_FILES;
  }
  async function init2(grammarsDir) {
    if (!initialised) {
      initialised = import_web_tree_sitter.default.init({
        locateFile: (file) => joinDir(grammarsDir, file)
      });
    }
    await initialised;
    init2.dir = grammarsDir;
  }
  async function languageFor(languageId) {
    const file = GRAMMAR_FILES[languageId];
    if (!file) throw new Error(`{other-project} Reader does not verbalize ${languageId}.`);
    const dir = init2.dir;
    if (!dir) throw new Error("{other-project} Reader verbalizer is not initialised.");
    let lang = languages.get(file);
    if (!lang) {
      lang = await import_web_tree_sitter.default.Language.load(joinDir(dir, file));
      languages.set(file, lang);
    }
    return lang;
  }
  async function verbalize(source, languageId, verbosity) {
    const rules = languageId === "csharp" ? csharpRules : typescriptRules;
    const lang = await languageFor(languageId);
    const parser = new import_web_tree_sitter.default();
    parser.setLanguage(lang);
    const tree = parser.parse(source);
    const ctx = new Ctx(rules, verbosity, source);
    try {
      if (verbosity === "skim") ctx.walkSkim(tree.rootNode);
      else ctx.walk(tree.rootNode);
    } finally {
      tree.delete();
      parser.delete();
    }
    return ctx.chunks;
  }
  function verbalizePlain(source) {
    return verbalizeMarkdown(source);
  }
  function splitLong(chunks, maxChars) {
    const out2 = [];
    for (const ch of chunks) {
      if (ch.text.length <= maxChars) {
        out2.push(ch);
        continue;
      }
      for (const piece of splitText(ch.text, maxChars)) out2.push({ ...ch, text: piece });
    }
    return out2;
  }
  function splitText(text, maxChars) {
    const pieces = [];
    const pack = (units, joiner) => {
      const packed = [];
      let acc = "";
      for (const u of units) {
        if (acc && (acc + joiner + u).length > maxChars) {
          packed.push(acc);
          acc = u;
        } else {
          acc = acc ? acc + joiner + u : u;
        }
      }
      if (acc) packed.push(acc);
      return packed;
    };
    const sentences = text.split(/(?<=[.!?])\s+(?=\S)/);
    for (const s of pack(sentences, " ")) {
      if (s.length <= maxChars) {
        pieces.push(s);
        continue;
      }
      const clauses = s.split(/(?<=[,;:])\s+(?=\S)/);
      for (const c of pack(clauses, " ")) {
        if (c.length <= maxChars) {
          pieces.push(c);
          continue;
        }
        const words = c.split(/\s+/);
        pieces.push(...pack(words, " "));
      }
    }
    return pieces.map((p) => p.trim()).filter(Boolean);
  }

  // src/chunker.ts
  function norm(s) {
    return s.replace(/\s+/g, " ").trim();
  }
  function endSentence3(t) {
    const u = t.trim().replace(/[,\s]+$/, "");
    if (!u) return "";
    return /[.!?:]$/.test(u) ? u : u + ".";
  }
  function lineStarts(src) {
    const out2 = [0];
    for (let i2 = 0; i2 < src.length; i2++) if (src[i2] === "\n") out2.push(i2 + 1);
    return out2;
  }
  function fromLines(b, src, chunks, lineShift, code) {
    const starts = lineStarts(src);
    const at = (line, col) => {
      const l = Math.max(0, Math.min(starts.length - 1, line + lineShift));
      return Math.min(src.length, starts[l] + Math.max(0, col));
    };
    return chunks.map((c) => ({ text: c.text, block: b, start: at(c.startLine, c.startCol), end: Math.max(at(c.startLine, c.startCol), at(c.endLine, c.endCol)), code }));
  }
  function proseChunks(b, src, max, prefix = "") {
    const sentences = [];
    const re = /[^]*?(?:[.!?]+(?=\s|$)|$)/g;
    let m;
    while ((m = re.exec(src)) !== null) {
      if (m[0].length === 0) {
        if (re.lastIndex >= src.length) break;
        re.lastIndex++;
        continue;
      }
      if (/\S/.test(m[0])) sentences.push({ start: m.index, end: m.index + m[0].length });
    }
    const out2 = [];
    let cur;
    const flush = () => {
      if (!cur) return;
      const text = norm(src.slice(cur.start, cur.end));
      const spoken = out2.length === 0 && prefix ? prefix + text : text;
      for (const piece of splitLong([{ text: spoken, startLine: 0, endLine: 0, startCol: 0, endCol: 0 }], max)) {
        out2.push({ text: piece.text, block: b, start: cur.start, end: cur.end, code: false });
      }
      cur = void 0;
    };
    for (const s of sentences) {
      if (cur && norm(src.slice(cur.start, s.end)).length > max) flush();
      cur = cur ? { start: cur.start, end: s.end } : { ...s };
    }
    flush();
    for (const c of out2) {
      while (c.start < c.end && /\s/.test(src[c.start])) c.start++;
      while (c.end > c.start && /\s/.test(src[c.end - 1])) c.end--;
    }
    return out2;
  }
  function rowChunk(b, block) {
    const cells = (block.cells ?? []).map((c) => norm(block.src.slice(c.start, c.end)));
    let text;
    if (block.headerRow) {
      text = `table with columns ${cells.filter(Boolean).join(", ")}`;
    } else {
      const h = block.header;
      text = cells.map((c, i2) => !c ? "" : h && h[i2] ? `${h[i2]}: ${c}` : c).filter(Boolean).join(". ");
    }
    text = endSentence3(text);
    return text ? [{ text, block: b, start: 0, end: block.src.length, code: false }] : [];
  }
  async function toChunks(blocks, verbosity, max, log2) {
    const out2 = [];
    for (let b = 0; b < blocks.length; b++) {
      const block = blocks[b];
      switch (block.kind) {
        case "heading":
          out2.push(...proseChunks(b, block.src, max, "heading, "));
          break;
        case "quote":
          out2.push(...proseChunks(b, block.src, max));
          break;
        case "prose":
          out2.push(...proseChunks(b, block.src, max));
          break;
        case "row":
          out2.push(...rowChunk(b, block));
          break;
        case "markdown":
          out2.push(...fromLines(b, block.src, splitLong(verbalizePlain(block.src), max), 0, false));
          break;
        case "code": {
          const lang = block.lang ?? "";
          if (lang && supportedLanguage(lang)) {
            try {
              out2.push(...fromLines(b, block.src, splitLong(await verbalize(block.src, lang, verbosity), max), 0, true));
              break;
            } catch (err2) {
              log2(`verbalize failed for ${lang}, reading line by line: ${String(err2)}`);
            }
          }
          const fenced = "```\n" + block.src.replace(/\n$/, "") + "\n```";
          out2.push(...fromLines(b, block.src, splitLong(verbalizePlain(fenced), max), -1, true));
          break;
        }
      }
    }
    return out2.filter((c) => c.text.trim().length > 0);
  }
  function mapWords(src, chunk, words) {
    const base = chunk.start;
    const text = src.slice(chunk.start, chunk.end);
    const lower = text.toLowerCase();
    const LOOKAHEAD = 240;
    const isAlnum = (ch) => /[\p{L}\p{N}]/u.test(ch);
    const edge = (i2) => {
      if (i2 <= 0 || i2 >= text.length) return true;
      const a = text[i2 - 1];
      const b = text[i2];
      if (!isAlnum(a) || !isAlnum(b)) return true;
      return a === a.toLowerCase() && b === b.toUpperCase() && new RegExp("\\p{L}", "u").test(a) && new RegExp("\\p{L}", "u").test(b) && a !== b;
    };
    const forward = (core, from, limit) => {
      let at = lower.indexOf(core, from);
      while (at >= 0 && at - from <= limit) {
        if (edge(at) && edge(at + core.length)) return at;
        at = lower.indexOf(core, at + 1);
      }
      return -1;
    };
    const backward = (core, before) => {
      let at = lower.lastIndexOf(core, before);
      while (at >= 0) {
        if (edge(at) && edge(at + core.length)) return at;
        if (at === 0) break;
        at = lower.lastIndexOf(core, at - 1);
      }
      return -1;
    };
    let cursor = 0;
    return words.map((w) => {
      const core = w.text.replace(/^[^\p{L}\p{N}]+|[^\p{L}\p{N}]+$/gu, "").toLowerCase();
      if (!core) return void 0;
      let at = forward(core, cursor, LOOKAHEAD);
      if (at >= 0) {
        cursor = at + core.length;
        return [base + at, base + cursor];
      }
      if (core.length < 3) return void 0;
      at = backward(core, cursor);
      if (at < 0) return void 0;
      return [base + at, base + at + core.length];
    });
  }

  // src/host.ts
  var HOST_NAME = "com.other-project.wtts";
  var KokoroHost = class {
    constructor(onStatus, log2) {
      this.onStatus = onStatus;
      this.log = log2;
    }
    port;
    ids = 0;
    pending = /* @__PURE__ */ new Map();
    starting;
    startWaiters = [];
    status = "stopped";
    setStatus(s, detail) {
      this.status = s;
      this.onStatus(s, detail);
      if (s === "ready") {
        for (const w of this.startWaiters) w.resolve();
        this.startWaiters = [];
        this.starting = void 0;
      } else if (s === "error" || s === "stopped") {
        for (const w of this.startWaiters) w.reject(new Error(detail || `kokoro ${s}`));
        this.startWaiters = [];
        this.starting = void 0;
      }
    }
    connect() {
      if (this.port) return this.port;
      const port = chrome.runtime.connectNative(HOST_NAME);
      this.port = port;
      port.onMessage.addListener((m) => this.receive(m));
      port.onDisconnect.addListener(() => {
        const why = chrome.runtime.lastError?.message ?? "host closed";
        this.log(`native host disconnected: ${why}`);
        this.port = void 0;
        for (const p of this.pending.values()) p.reject(new Error(why));
        this.pending.clear();
        this.setStatus(this.status === "stopped" ? "stopped" : "error", why);
      });
      return port;
    }
    /** Starts the bridge and the Kokoro service; resolves when the service says ready (about 8 to 14 s cold). */
    start(voice, device) {
      if (this.port && this.status === "ready") return Promise.resolve();
      if (this.starting) return this.starting;
      this.starting = new Promise((resolve, reject) => {
        this.startWaiters.push({ resolve, reject });
        try {
          this.connect().postMessage({ type: "start", voice, device });
        } catch (err2) {
          this.setStatus("error", String(err2));
        }
      });
      return this.starting;
    }
    /** Ends the service and the bridge with it. */
    stop() {
      this.cancelAll();
      const port = this.port;
      this.port = void 0;
      this.status = "stopped";
      try {
        port?.postMessage({ type: "stop" });
        port?.disconnect();
      } catch {
      }
      this.setStatus("stopped", "");
    }
    synthesize(text, speed, priority, signal) {
      if (signal.aborted) return Promise.reject(new Error("cancelled"));
      const port = this.port;
      if (!port || this.status !== "ready") return Promise.reject(new Error("kokoro is not running"));
      const id = ++this.ids;
      return new Promise((resolve, reject) => {
        const onAbort = () => {
          if (!this.pending.delete(id)) return;
          try {
            port.postMessage({ type: "cancel", ids: [id] });
          } catch {
          }
          reject(new Error("cancelled"));
        };
        signal.addEventListener("abort", onAbort, { once: true });
        this.pending.set(id, {
          resolve: (s) => {
            signal.removeEventListener("abort", onAbort);
            resolve(s);
          },
          reject: (e) => {
            signal.removeEventListener("abort", onAbort);
            reject(e);
          }
        });
        port.postMessage({ type: "synth", id, text, speed, priority });
      });
    }
    cancelAll() {
      const ids = [...this.pending.keys()];
      for (const p of this.pending.values()) p.reject(new Error("cancelled"));
      this.pending.clear();
      if (ids.length && this.port) {
        try {
          this.port.postMessage({ type: "cancel", ids });
        } catch {
        }
      }
    }
    receive(m) {
      switch (m.type) {
        case "status":
          this.log(`kokoro ${m.status} ${m.detail}`);
          this.setStatus(m.status, m.detail);
          return;
        case "pong":
          return;
        case "done": {
          const p = this.pending.get(m.id);
          if (!p) return;
          if (!m.ok) {
            this.pending.delete(m.id);
            p.reject(new Error(m.cancelled ? "cancelled" : m.error || "kokoro failed"));
            return;
          }
          p.done = { words: m.words ?? [], duration: m.duration ?? 0, cached: !!m.cached, parts: [], expected: m.parts ?? 0 };
          if (p.done.expected === 0) this.finish(m.id, p);
          return;
        }
        case "part": {
          const p = this.pending.get(m.id);
          if (!p || !p.done) return;
          p.done.parts[m.index] = m.data;
          if (p.done.parts.filter((x) => x !== void 0).length === p.done.expected) this.finish(m.id, p);
          return;
        }
      }
    }
    finish(id, p) {
      this.pending.delete(id);
      const d = p.done;
      const chunks = d.parts.map((b64) => {
        const bin = atob(b64);
        const bytes = new Uint8Array(bin.length);
        for (let i2 = 0; i2 < bin.length; i2++) bytes[i2] = bin.charCodeAt(i2);
        return bytes;
      });
      p.resolve({ audio: new Blob(chunks, { type: "audio/wav" }), words: d.words, duration: d.duration, cached: d.cached });
    }
  };

  // src/panel.ts
  var DEBOUNCE_MS = 250;
  var PREFETCH_DELAY_MS = 1e3;
  var PREFETCH = 3;
  var CHUNK_MAX = 600;
  var VERBOSITIES = ["skim", "normal", "literal"];
  var settings = { rate: 1, pace: 1.3, verbosity: "normal", voice: "af_heart", device: "auto", highlight: true, wordMax: 110 };
  var $ = (id) => document.getElementById(id);
  var audio = $("a");
  var word = $("word");
  var wordText = $("wordText");
  var now = $("now");
  var pos = $("pos");
  var notice = $("notice");
  var enableBtn = $("enable");
  var rateInput = $("rate");
  var rateText = $("rateText");
  var pauseBtn = $("pause");
  var startBtn = $("start");
  var backBtn = $("back");
  var forwardBtn = $("forward");
  var svcState = $("svcState");
  var svcBtn = $("svcBtn");
  var verbosityBtn = $("verbosity");
  var paceInput = $("pace");
  var voiceInput = $("voice");
  var hlInput = $("hl");
  audio.preservesPitch = true;
  var session;
  var playIds = 0;
  var beginning = false;
  var serviceStatus = "stopped";
  var serviceDetail = "";
  var verbalizerReady;
  function log(line) {
    console.log(`[wtts] ${line}`);
  }
  var host = new KokoroHost((s, detail) => {
    serviceStatus = s;
    serviceDetail = detail;
    render();
  }, log);
  function say(text) {
    notice.textContent = text;
  }
  async function activeTabId() {
    const [tab] = await chrome.tabs.query({ active: true, currentWindow: true });
    return tab?.id;
  }
  async function inject(tabId) {
    try {
      await chrome.scripting.executeScript({ target: { tabId }, files: ["content.js"] });
      return true;
    } catch (err2) {
      log(`inject failed: ${String(err2)}`);
      say("{other-project} Reader cannot reach this page yet. Click the WTTS toolbar button or press Alt+Shift+R on the page, then try again. Browser pages (edge://, the store) cannot be read.");
      return false;
    }
  }
  function toPage(tabId, m) {
    return chrome.tabs.sendMessage(tabId, m).catch((err2) => {
      log(`page message ${m.type} failed: ${String(err2)}`);
      return void 0;
    });
  }
  function localVoice() {
    const voices = speechSynthesis.getVoices().filter((v) => v.localService);
    return voices.find((v) => v.lang.startsWith("en") && v.default) ?? voices.find((v) => v.lang.startsWith("en")) ?? voices[0];
  }
  async function chooseEngine() {
    try {
      await host.start(settings.voice, settings.device);
      return "kokoro";
    } catch (err2) {
      log(`kokoro unavailable: ${String(err2)}`);
      const v = localVoice();
      if (!v) {
        say(`Kokoro is not available (${String(err2)}) and Edge has no offline voice to fall back to.`);
        return void 0;
      }
      say(`Kokoro is not available (${String(err2)}). Reading with the offline Windows voice ${v.name} for now; Read tries Kokoro again.`);
      return "browser";
    }
  }
  function chunkIndexAt(s, p) {
    for (let i2 = 0; i2 < s.chunks.length; i2++) {
      const c = s.chunks[i2];
      if (c.block > p.block || c.block === p.block && c.end > p.offset) return i2;
    }
    return Math.max(0, s.chunks.length - 1);
  }
  async function begin(mode, tabId) {
    if (beginning) {
      log(`begin ${mode} ignored: a begin is already in flight`);
      return;
    }
    beginning = true;
    try {
      await beginNow(mode, tabId);
    } finally {
      beginning = false;
    }
  }
  async function beginNow(mode, tabIdGiven) {
    stop2();
    say("");
    const tabId = tabIdGiven ?? await activeTabId();
    if (tabId === void 0) return;
    setBusy(true, "reading the page");
    try {
      if (!await inject(tabId)) return;
      const page = await toPage(tabId, { type: "wtts-extract" });
      if (!page || page.blocks.length === 0) {
        say("Nothing to read on this page.");
        return;
      }
      verbalizerReady ??= init2(chrome.runtime.getURL("grammars"));
      await verbalizerReady.catch((err2) => log(`verbalizer init failed: ${String(err2)}`));
      let chunks = await toChunks(page.blocks, settings.verbosity, CHUNK_MAX, log);
      let index = 0;
      let fixed = false;
      if (mode === "selection") {
        const sel = await toPage(tabId, { type: "wtts-selection" });
        if (sel?.from && sel.to) {
          const { from, to } = sel;
          chunks = chunks.filter((c) => (c.block > from.block || c.block === from.block && c.end > from.offset) && (c.block < to.block || c.block === to.block && c.start < to.offset));
          fixed = true;
        }
      } else if (mode === "cursor") {
        const at = await toPage(tabId, { type: "wtts-caret" });
        if (at) index = chunkIndexAt({ chunks }, at);
      }
      if (chunks.length === 0) {
        say("Nothing to read there.");
        return;
      }
      setBusy(true, "starting the Kokoro service");
      const engine = await chooseEngine();
      if (!engine) return;
      const s = { tabId, blocks: page.blocks, chunks, fixed, index, playId: 0, paused: false, engine, synth: /* @__PURE__ */ new Map(), wordRanges: [] };
      session = s;
      log(`session ${chunks.length} chunks from ${index + 1}, engine ${engine}, ${page.url}`);
      await playCurrent(s);
    } finally {
      if (!session) setBusy(false);
    }
  }
  function synthAt(s, i2, priority) {
    const have = s.synth.get(i2);
    if (have) return have.promise;
    const ctrl = new AbortController();
    const promise = host.synthesize(s.chunks[i2].text, settings.pace, priority, ctrl.signal);
    const entry = { promise, ctrl };
    s.synth.set(i2, entry);
    promise.then(
      (r) => log(`${r.cached ? "cache" : "kokoro"} ${i2 + 1}/${s.chunks.length} ${priority} \xB7 ${r.words.length} words`),
      () => {
        if (s.synth.get(i2) === entry) s.synth.delete(i2);
      }
    );
    return promise;
  }
  function cancelInFlight(s) {
    for (const f of s.synth.values()) f.ctrl.abort();
    s.synth.clear();
    if (s.prefetchTimer) {
      clearTimeout(s.prefetchTimer);
      s.prefetchTimer = void 0;
    }
  }
  function schedulePrefetch(s, playId) {
    if (s.engine !== "kokoro") return;
    if (s.prefetchTimer) clearTimeout(s.prefetchTimer);
    s.prefetchTimer = window.setTimeout(() => {
      s.prefetchTimer = void 0;
      if (session !== s || s.playId !== playId || s.paused) return;
      for (let k = s.index + 1; k <= Math.min(s.chunks.length - 1, s.index + PREFETCH); k++) void synthAt(s, k, "prefetch").catch(() => void 0);
    }, PREFETCH_DELAY_MS);
  }
  async function playCurrent(s) {
    if (session !== s) return;
    const i2 = s.index;
    const playId = ++playIds;
    s.playId = playId;
    s.paused = false;
    const chunk = s.chunks[i2];
    now.textContent = chunk.text;
    setBusy(true);
    render();
    if (s.engine === "browser") {
      s.wordRanges = [];
      playBrowser(playId, chunk.text);
      return;
    }
    try {
      const synth = await synthAt(s, i2, "current");
      if (session !== s || s.playId !== playId) return;
      s.wordRanges = chunk.code ? [] : mapWords(s.blocks[chunk.block].src, chunk, synth.words);
      s.reached = { block: chunk.block, offset: chunk.start };
      playAudio(playId, synth.audio, chunk.text, synth.words);
    } catch (err2) {
      if (session !== s || s.playId !== playId) return;
      if (String(err2).includes("cancelled")) return;
      log(`synthesis failed: ${String(err2)}`);
      say(`{other-project} Reader: ${String(err2)}`);
      finish();
    }
  }
  function onPlaying(playId) {
    const s = session;
    if (!s || s.playId !== playId) return;
    const c = s.chunks[s.index];
    setBusy(false);
    if (settings.highlight) void toPage(s.tabId, { type: "wtts-mark", block: c.block, start: c.start, end: c.end, scroll: true });
    render();
    schedulePrefetch(s, playId);
  }
  function onEnded(playId) {
    const s = session;
    if (!s || s.playId !== playId || s.paused) return;
    if (s.index + 1 < s.chunks.length) {
      s.index += 1;
      void playCurrent(s);
    } else {
      finish();
    }
  }
  function onWord(playId, index) {
    const s = session;
    if (!s || s.playId !== playId) return;
    const r = s.wordRanges[index];
    if (!r) return;
    const c = s.chunks[s.index];
    s.reached = { block: c.block, offset: r[0] };
    if (settings.highlight) void toPage(s.tabId, { type: "wtts-word", block: c.block, start: r[0], end: r[1] });
  }
  function step(delta) {
    const s = session;
    if (!s) return;
    s.index = Math.max(0, Math.min(s.chunks.length - 1, s.index + delta));
    s.playId = 0;
    s.paused = false;
    cancelInFlight(s);
    stopAudio();
    const c = s.chunks[s.index];
    now.textContent = c.text;
    s.reached = { block: c.block, offset: c.start };
    if (settings.highlight) void toPage(s.tabId, { type: "wtts-mark", block: c.block, start: c.start, end: c.end, scroll: true });
    setBusy(true);
    render();
    if (s.debounce) clearTimeout(s.debounce);
    s.debounce = window.setTimeout(() => {
      s.debounce = void 0;
      if (session === s) void playCurrent(s);
    }, DEBOUNCE_MS);
  }
  async function pauseOrRead(tabId) {
    const s = session;
    if (!s) {
      await begin("cursor", tabId);
      return;
    }
    if (!s.paused && s.playId !== 0) {
      s.paused = true;
      s.playId = 0;
      if (s.debounce) clearTimeout(s.debounce);
      if (s.prefetchTimer) clearTimeout(s.prefetchTimer);
      s.debounce = s.prefetchTimer = void 0;
      stopAudio();
      const at2 = s.reached ?? { block: s.chunks[s.index].block, offset: s.chunks[s.index].start };
      void toPage(s.tabId, { type: "wtts-set-caret", block: at2.block, offset: at2.offset });
      setBusy(false);
      render();
      return;
    }
    if (s.engine === "browser") {
      const engine = await chooseEngine();
      if (session !== s) return;
      if (engine === "kokoro") {
        s.engine = "kokoro";
        say("");
      }
    } else if (host.status !== "ready") {
      try {
        await host.start(settings.voice, settings.device);
      } catch (err2) {
        say(`Kokoro is not available: ${String(err2)}`);
        return;
      }
    }
    const at = await toPage(s.tabId, { type: "wtts-caret" });
    if (at) s.index = chunkIndexAt(s, at);
    await playCurrent(s);
  }
  function finish() {
    const s = session;
    if (s) {
      if (s.debounce) clearTimeout(s.debounce);
      if (s.prefetchTimer) clearTimeout(s.prefetchTimer);
      void toPage(s.tabId, { type: "wtts-clear" });
    }
    session = void 0;
    stopAudio();
    setBusy(false);
    setWord("{other-project} Reader", true);
    render();
  }
  function stop2() {
    if (session) {
      cancelInFlight(session);
      host.cancelAll();
    }
    finish();
  }
  var current;
  var raf = 0;
  var lastWordIdx = -1;
  var awaitingGesture = false;
  function fitWord() {
    const availW = word.clientWidth - 8;
    const availH = word.clientHeight - 4;
    if (availW <= 0 || availH <= 0) return;
    const MIN = 14;
    let lo = MIN;
    let hi = Math.max(MIN, Math.min(settings.wordMax, Math.floor(availH / 1.1)));
    word.style.fontSize = hi + "px";
    if (wordText.scrollWidth <= availW) return;
    while (hi - lo > 1) {
      const mid = lo + hi >> 1;
      word.style.fontSize = mid + "px";
      if (wordText.scrollWidth <= availW) lo = mid;
      else hi = mid;
    }
    word.style.fontSize = lo + "px";
  }
  function setWord(text, dim) {
    wordText.textContent = text;
    word.classList.toggle("dim", dim);
    fitWord();
  }
  function setBusy(on, label) {
    word.classList.toggle("busy", on);
    if (!on && !session) word.classList.add("dim");
    if (label) now.textContent = label;
    for (const b of [startBtn, backBtn, forwardBtn]) b.disabled = on && !session;
  }
  function revoke() {
    if (current) URL.revokeObjectURL(current.url);
  }
  function stopAudio() {
    audio.pause();
    revoke();
    current = void 0;
    audio.removeAttribute("src");
    audio.load();
    if (raf) cancelAnimationFrame(raf);
    raf = 0;
    speechSynthesis.cancel();
  }
  function tick() {
    if (!current || audio.paused) {
      raf = 0;
      return;
    }
    const t = audio.currentTime;
    let idx = -1;
    for (let i2 = 0; i2 < current.words.length; i2++) {
      if (t >= current.words[i2].start) idx = i2;
      else break;
    }
    if (idx !== lastWordIdx && idx >= 0) {
      lastWordIdx = idx;
      setWord(current.words[idx].text, false);
      onWord(current.playId, idx);
    }
    raf = requestAnimationFrame(tick);
  }
  function playAudio(playId, wav, label, words) {
    revoke();
    current = { playId, url: URL.createObjectURL(wav), words, label };
    startCurrent();
  }
  function startCurrent() {
    const c = current;
    if (!c) return;
    audio.src = c.url;
    audio.playbackRate = settings.rate;
    audio.currentTime = 0;
    lastWordIdx = -1;
    if (c.words.length === 0) setWord(c.label, false);
    audio.play().then(
      () => {
        awaitingGesture = false;
        enableBtn.classList.remove("show");
        onPlaying(c.playId);
        if (!raf) raf = requestAnimationFrame(tick);
      },
      (err2) => {
        if (String(err2).includes("NotAllowedError")) {
          awaitingGesture = true;
          enableBtn.classList.add("show");
          setBusy(false);
          setWord("click Enable audio once", true);
          return;
        }
        log(`play failed: ${String(err2)}`);
      }
    );
  }
  audio.addEventListener("ended", () => {
    const id = current?.playId;
    revoke();
    current = void 0;
    if (raf) cancelAnimationFrame(raf);
    raf = 0;
    if (id !== void 0) onEnded(id);
  });
  audio.addEventListener("play", () => {
    if (!raf) raf = requestAnimationFrame(tick);
  });
  function playBrowser(playId, text) {
    speechSynthesis.cancel();
    const u = new SpeechSynthesisUtterance(text);
    const v = localVoice();
    if (v) u.voice = v;
    u.rate = Math.min(10, Math.max(0.1, settings.rate * settings.pace));
    const tokens = [];
    for (const m of text.matchAll(/\S+/g)) tokens.push({ start: m.index ?? 0, text: m[0] });
    const s = session;
    if (s) {
      const c = s.chunks[s.index];
      s.wordRanges = c.code ? [] : mapWords(s.blocks[c.block].src, c, tokens);
    }
    u.onstart = () => onPlaying(playId);
    u.onboundary = (e) => {
      if (e.name !== "word") return;
      let idx = -1;
      for (let i2 = 0; i2 < tokens.length; i2++) if (tokens[i2].start <= e.charIndex) idx = i2;
      if (idx < 0) return;
      setWord(tokens[idx].text, false);
      onWord(playId, idx);
    };
    u.onend = () => onEnded(playId);
    u.onerror = (e) => {
      if (e.error !== "interrupted" && e.error !== "canceled") log(`speech error ${e.error}`);
    };
    speechSynthesis.speak(u);
  }
  function render() {
    const s = session;
    const reading = !!s && !s.paused && s.playId !== 0;
    pauseBtn.textContent = reading ? "Pause" : "Read";
    pauseBtn.className = reading ? "yellow" : "green";
    const status = !s ? "idle" : s.paused ? "paused" : reading ? "playing" : "loading";
    pos.textContent = (s ? `chunk ${s.index + 1} of ${s.chunks.length} \xB7 ${s.engine} \xB7 ` : "") + `${settings.verbosity} \xB7 ${status}`;
    svcState.textContent = `kokoro: ${serviceStatus}${serviceDetail ? ` (${serviceDetail})` : ""}`;
    const up = serviceStatus === "ready" || serviceStatus === "starting";
    svcBtn.textContent = up ? "End service" : "Start service";
    svcBtn.className = up ? "red" : "green";
    rateInput.value = String(settings.rate);
    rateText.textContent = settings.rate.toFixed(2) + "x";
    verbosityBtn.textContent = settings.verbosity;
  }
  function flash(b) {
    b.classList.add("flash");
    setTimeout(() => b.classList.remove("flash"), 220);
  }
  function save() {
    void chrome.storage.local.set({ settings });
  }
  enableBtn.addEventListener("click", () => {
    enableBtn.classList.remove("show");
    if (awaitingGesture) {
      awaitingGesture = false;
      startCurrent();
    }
  });
  startBtn.addEventListener("click", () => void begin("top"));
  pauseBtn.addEventListener("click", () => void pauseOrRead());
  backBtn.addEventListener("click", () => {
    flash(backBtn);
    step(-1);
  });
  forwardBtn.addEventListener("click", () => {
    flash(forwardBtn);
    step(1);
  });
  svcBtn.addEventListener("click", () => {
    if (serviceStatus === "ready" || serviceStatus === "starting") {
      stop2();
      host.stop();
    } else {
      host.start(settings.voice, settings.device).catch((err2) => say(`Kokoro did not start: ${String(err2)}`));
    }
  });
  rateInput.addEventListener("input", () => {
    settings.rate = Number(rateInput.value);
    audio.playbackRate = settings.rate;
    rateText.textContent = settings.rate.toFixed(2) + "x";
  });
  rateInput.addEventListener("change", save);
  verbosityBtn.addEventListener("click", () => {
    settings.verbosity = VERBOSITIES[(VERBOSITIES.indexOf(settings.verbosity) + 1) % VERBOSITIES.length];
    save();
    render();
  });
  paceInput.addEventListener("change", () => {
    const v = Number(paceInput.value);
    if (v >= 0.5 && v <= 2) settings.pace = v;
    save();
  });
  voiceInput.addEventListener("change", () => {
    settings.voice = voiceInput.value.trim() || "af_heart";
    save();
    host.stop();
  });
  hlInput.addEventListener("change", () => {
    settings.highlight = hlInput.checked;
    save();
    if (!settings.highlight && session) void toPage(session.tabId, { type: "wtts-clear" });
  });
  window.addEventListener("resize", fitWord);
  new ResizeObserver(fitWord).observe(word);
  function run2(cmd) {
    log(`command ${cmd.action}`);
    switch (cmd.action) {
      case "begin":
        void begin("top", cmd.tabId);
        break;
      case "read":
        void pauseOrRead(cmd.tabId);
        break;
      case "selection":
        void begin("selection", cmd.tabId);
        break;
      case "pause":
        void pauseOrRead(cmd.tabId);
        break;
      case "back":
        step(-1);
        break;
      case "forward":
        step(1);
        break;
    }
  }
  chrome.runtime.onMessage.addListener((m) => {
    if (m?.type === "wtts-command") {
      void chrome.storage.session.remove("pending");
      run2(m);
    }
  });
  chrome.tabs.onUpdated.addListener((tabId, info2) => {
    if (session && tabId === session.tabId && info2.status === "loading") {
      log("the page navigated; stopping");
      stop2();
    }
  });
  chrome.tabs.onRemoved.addListener((tabId) => {
    if (session && tabId === session.tabId) stop2();
  });
  void (async () => {
    const stored = (await chrome.storage.local.get("settings")).settings;
    Object.assign(settings, stored ?? {});
    paceInput.value = String(settings.pace);
    voiceInput.value = settings.voice;
    hlInput.checked = settings.highlight;
    render();
    const pending = (await chrome.storage.session.get("pending")).pending;
    if (pending && Date.now() - pending.at < 1e4) {
      await chrome.storage.session.remove("pending");
      run2(pending);
    }
  })();
  speechSynthesis.getVoices();
})();

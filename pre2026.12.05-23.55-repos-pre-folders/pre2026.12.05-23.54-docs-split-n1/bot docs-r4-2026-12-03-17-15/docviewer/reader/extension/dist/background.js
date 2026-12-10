"use strict";
(() => {
  // src/background.ts
  chrome.runtime.onInstalled.addListener(() => {
    chrome.contextMenus.create({ id: "wtts-read", title: "WTTS: Read from here", contexts: ["page", "selection", "link"] });
    chrome.contextMenus.create({ id: "wtts-selection", title: "WTTS: Read selection", contexts: ["selection"] });
    chrome.contextMenus.create({ id: "wtts-begin", title: "WTTS: Read page from the top", contexts: ["page"] });
  });
  function openPanel(windowId) {
    if (windowId !== void 0) chrome.sidePanel.open({ windowId }).catch((err) => console.log(`[wtts] side panel: ${String(err)}`));
  }
  async function inject(tabId) {
    try {
      await chrome.scripting.executeScript({ target: { tabId }, files: ["content.js"] });
    } catch (err) {
      console.log(`[wtts] inject: ${String(err)}`);
    }
  }
  async function send(action, tabId) {
    if (tabId !== void 0) await inject(tabId);
    const cmd = { type: "wtts-command", action, tabId, at: Date.now() };
    await chrome.storage.session.set({ pending: cmd });
    chrome.runtime.sendMessage(cmd).catch(() => {
    });
  }
  chrome.action.onClicked.addListener((tab) => {
    openPanel(tab.windowId);
    if (tab.id !== void 0) void inject(tab.id);
  });
  chrome.contextMenus.onClicked.addListener((info, tab) => {
    openPanel(tab?.windowId);
    const action = info.menuItemId === "wtts-selection" ? "selection" : info.menuItemId === "wtts-begin" ? "begin" : "read";
    void send(action, tab?.id);
  });
  chrome.commands.onCommand.addListener((command, tab) => {
    openPanel(tab?.windowId);
    const action = command === "back" ? "back" : command === "forward" ? "forward" : "read";
    void send(action, tab?.id);
  });
})();

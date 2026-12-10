import type { PanelCommand } from './messages';

/**
 * The toolbar button, the page's context menu and the keyboard shortcuts. Each is a user gesture, so
 * each opens the side panel and grants activeTab on the page; the command then goes to the panel, or
 * waits in session storage when the panel is only now opening.
 */

chrome.runtime.onInstalled.addListener(() => {
  chrome.contextMenus.create({ id: 'wtts-read', title: 'WTTS: Read from here', contexts: ['page', 'selection', 'link'] });
  chrome.contextMenus.create({ id: 'wtts-selection', title: 'WTTS: Read selection', contexts: ['selection'] });
  chrome.contextMenus.create({ id: 'wtts-begin', title: 'WTTS: Read page from the top', contexts: ['page'] });
});

function openPanel(windowId: number | undefined): void {
  // Must run inside the gesture, before any await.
  if (windowId !== undefined) chrome.sidePanel.open({ windowId }).catch((err) => console.log(`[wtts] side panel: ${String(err)}`));
}

async function inject(tabId: number): Promise<void> {
  try {
    await chrome.scripting.executeScript({ target: { tabId }, files: ['content.js'] });
  } catch (err) {
    console.log(`[wtts] inject: ${String(err)}`);
  }
}

async function send(action: PanelCommand['action'], tabId: number | undefined): Promise<void> {
  if (tabId !== undefined) await inject(tabId);
  const cmd: PanelCommand = { type: 'wtts-command', action, tabId, at: Date.now() };
  await chrome.storage.session.set({ pending: cmd });
  chrome.runtime.sendMessage(cmd).catch(() => {
    // The panel is still opening; it picks the command up from session storage.
  });
}

chrome.action.onClicked.addListener((tab) => {
  openPanel(tab.windowId);
  if (tab.id !== undefined) void inject(tab.id);
});

chrome.contextMenus.onClicked.addListener((info, tab) => {
  openPanel(tab?.windowId);
  const action = info.menuItemId === 'wtts-selection' ? 'selection' : info.menuItemId === 'wtts-begin' ? 'begin' : 'read';
  void send(action, tab?.id);
});

chrome.commands.onCommand.addListener((command, tab) => {
  openPanel(tab?.windowId);
  const action = command === 'back' ? 'back' : command === 'forward' ? 'forward' : 'read';
  void send(action, tab?.id);
});

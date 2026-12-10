
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180822580(undefined *object_address,float frame_argument)

{
  uint uVar1;
  longlong lVar2;
  code *pcVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined *puStack_28;
  
  if (*(int *)(_DAT_184320808 + 0xfc) == 6) {
    if (*(char *)(*(longlong *)(*(longlong *)(object_address + 0x1870) + 0x18) + 0x348) == '\x02') {
      *(undefined4 *)(object_address + 0x17ac) = _DAT_182b14a6c;
    }
    else {
      *(undefined4 *)(object_address + 0x17ac) = _DAT_182b5a128;
    }
  }
  else if (*(int *)(_DAT_184320808 + 0xfc) == 7) {
    puStack_28 = &UNK_182b54150;
    uStack_38 = 0x82b540c0;
    uStack_34 = 1;
    uStack_30 = 0x1c9;
    uStack_2c = 0;
    pcVar3 = (code *)_EnterScopeInternalBudgetFlags___VProfScopeHelper__0A__0A___SAP6AXXZPEBDAEAUVProfBudgetGroupCallSite__AEBVCUtlSourceLocation___Z
                               (&UNK_182b54160,0x183703528,&uStack_38);
    FUN_18082f4a0(object_address);
    FUN_18084c450(object_address,frame_argument);
    FUN_18082fa50(object_address);
    (**(code **)(*(longlong *)object_address + 0xf38))(object_address);
    (*pcVar3)();
  }
  puStack_28 = &UNK_182b540a0;
  uStack_38 = 0x82b540c0;
  uStack_34 = 1;
  uStack_30 = 0x125;
  uStack_2c = 0;
  pcVar3 = (code *)_EnterScopeInternalBudgetFlags___VProfScopeHelper__00_0A___SAP6AXXZPEBDAEAUVProfBudgetGroupCallSite__AEBVCUtlSourceLocation___Z
                             (&UNK_182b54120,0x183703518,&uStack_38);
  FUN_1807e0080(object_address);
  uVar1 = *(uint *)(*(longlong *)(object_address + 0x1868) + 0xd38);
  if ((uVar1 == 0xffffffff) || (_DAT_1839cbf50 == 0)) goto LAB_18082279a;
  if ((uVar1 == 0xfffffffe) ||
     ((lVar2 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar1 & 0x7fff) >> 9) * 8), lVar2 == 0 ||
      (plVar4 = (longlong *)((ulonglong)(uVar1 & 0x1ff) * 0x70 + lVar2), plVar4 == (longlong *)0x0))
     )) {
    plVar4 = (longlong *)0x0;
  }
  else if (*(uint *)(plVar4 + 2) != uVar1) {
    plVar4 = (longlong *)0x0;
  }
  if ((plVar4 == (longlong *)0x0) || (*plVar4 == 0)) goto LAB_18082279a;
  if (_DAT_1839cbf50 == 0) {
LAB_180822774:
    uVar6 = 0;
  }
  else {
    if (((uVar1 == 0xfffffffe) ||
        (lVar2 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar1 & 0x7fff) >> 9) * 8), lVar2 == 0)
        ) || (puVar5 = (undefined8 *)((ulonglong)(uVar1 & 0x1ff) * 0x70 + lVar2),
             puVar5 == (undefined8 *)0x0)) {
      puVar5 = (undefined8 *)0x0;
    }
    else if (*(uint *)(puVar5 + 2) != uVar1) {
      puVar5 = (undefined8 *)0x0;
    }
    if (puVar5 == (undefined8 *)0x0) goto LAB_180822774;
    uVar6 = *puVar5;
  }
  FUN_181bc7be0(uVar6,object_address + 0x17c0,1,0,_DAT_1829d740c);
LAB_18082279a:
  FUN_1807e5720(object_address);
  (*pcVar3)();
  if (*(char *)(_DAT_183c627a0 + 0x58) != '\0') {
    func_0x000180e30850(object_address,0x20000);
    uVar6 = FUN_180e1cb90(object_address);
    FUN_181dbb1b0(uVar6,_DAT_1829d7380,0xff,0,0,1,_DAT_1829d7304);
  }
  return;
}



/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806127e0(longlong *param_1,longlong param_2)

{
  uint *puVar1;
  uint uVar2;
  byte bVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined *puStack_18;
  
  uVar7 = 0;
  if (((param_1[0x1a8] != 0) && (uVar2 = *(uint *)(param_1[0x1a8] + 0x48), uVar2 != 0xffffffff)) &&
     (_DAT_1839cbf50 != 0)) {
    if (((uVar2 == 0xfffffffe) ||
        (lVar6 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar2 & 0x7fff) >> 9) * 8), lVar6 == 0)
        ) || (plVar4 = (longlong *)((ulonglong)(uVar2 & 0x1ff) * 0x70 + lVar6),
             plVar4 == (longlong *)0x0)) {
      plVar4 = (longlong *)0x0;
    }
    else if (*(uint *)(plVar4 + 2) != uVar2) {
      plVar4 = (longlong *)0x0;
    }
    if (plVar4 != (longlong *)0x0) {
      lVar6 = *plVar4;
      goto LAB_18061285a;
    }
  }
  lVar6 = 0;
LAB_18061285a:
  if (lVar6 == param_2) {
    if (param_2 != 0) {
      return;
    }
  }
  else {
    if (param_2 != 0) {
      uStack_28 = 0x82b042d0;
      uStack_24 = 1;
      uStack_20 = 0x1488;
      uStack_1c = 0;
      puStack_18 = &UNK_182b04a78;
      (**(code **)(*param_1 + 0xd50))(param_1,_DAT_183bcac84,&uStack_28);
    }
    plVar4 = (longlong *)param_1[0x1a8];
    if (((plVar4 != (longlong *)0x0) && (uVar2 = *(uint *)(plVar4 + 9), uVar2 != 0xffffffff)) &&
       (_DAT_1839cbf50 != 0)) {
      if (((uVar2 == 0xfffffffe) ||
          (lVar6 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar2 & 0x7fff) >> 9) * 8),
          lVar6 == 0)) ||
         (puVar5 = (undefined8 *)((ulonglong)(uVar2 & 0x1ff) * 0x70 + lVar6),
         puVar5 == (undefined8 *)0x0)) {
        puVar5 = (undefined8 *)0x0;
      }
      else if (*(uint *)(puVar5 + 2) != uVar2) {
        puVar5 = (undefined8 *)0x0;
      }
      if (puVar5 != (undefined8 *)0x0) {
        uVar7 = *puVar5;
      }
    }
    (**(code **)(*plVar4 + 0x100))(plVar4,param_2);
    (**(code **)(*param_1 + 0xda0))(param_1,uVar7,param_2);
    if (param_2 != 0) {
      *(undefined1 *)((longlong)param_1 + 0xf69) = 0;
      return;
    }
  }
  uVar2 = _DAT_183bcac84;
  if (_DAT_183bcac84 != 0xffffffff) {
    bVar3 = (byte)_DAT_183bcac84;
    if (*(char *)((longlong)param_1 + 0xd34) == '\0') {
      if ((_DAT_183bcac84 != _DAT_183bcac58) &&
         (puVar1 = (uint *)((longlong)param_1 +
                           (ulonglong)((_DAT_183bcac84 & 0xffff) >> 5) * 4 + 0xc58),
         *puVar1 = *puVar1 & ~(1 << (bVar3 & 0x1f)), uVar2 != _DAT_183bcac58)) {
        puVar1 = (uint *)((longlong)param_1 + (ulonglong)((uVar2 & 0xffff) >> 5) * 4 + 0xca0);
        *puVar1 = *puVar1 & ~(1 << (bVar3 & 0x1f));
      }
    }
    else if ((_DAT_183bcac84 != _DAT_183bcac58) &&
            (puVar1 = (uint *)((longlong)param_1 +
                              (ulonglong)((_DAT_183bcac84 & 0xffff) >> 5) * 4 + 0xce8),
            *puVar1 = *puVar1 & ~(1 << (bVar3 & 0x1f)), uVar2 != _DAT_183bcac58)) {
      puVar1 = (uint *)((longlong)param_1 + (ulonglong)((uVar2 & 0xffff) >> 5) * 4 + 0xd0c);
      *puVar1 = *puVar1 | 1 << (bVar3 & 0x1f);
      return;
    }
  }
  return;
}


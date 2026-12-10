
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807e5720(longlong param_1)

{
  longlong lVar1;
  undefined4 uVar2;
  ulonglong *puVar3;
  longlong lVar4;
  undefined8 *puVar5;
  uint *puVar6;
  ulonglong *puVar7;
  longlong *plVar8;
  
  lVar1 = param_1 + 0x17c0;
  *(undefined8 *)(param_1 + 0x1724) = 0;
  *(undefined4 *)(param_1 + 0x172c) = 0;
  *(undefined8 *)(param_1 + 0x1730) = 0;
  *(undefined8 *)(param_1 + 0x1738) = 0;
  FUN_181d13530(lVar1);
  puVar6 = (uint *)(param_1 + 0x17e0);
  plVar8 = (longlong *)(param_1 + 0x1808);
  if (lVar1 == 0) {
    puVar6 = (uint *)0x10;
  }
  puVar7 = (ulonglong *)(param_1 + 0x17d8);
  *puVar6 = *puVar6 | 1;
  if (lVar1 == 0) {
    plVar8 = (longlong *)0x38;
  }
  lVar4 = *plVar8;
  if (lVar4 == 0) {
    puVar3 = puVar7;
    if (lVar1 == 0) {
      puVar3 = (ulonglong *)0x8;
    }
    puVar5 = (undefined8 *)(*puVar3 & 0xfffffffffffffffc);
    if ((*puVar3 & 1) != 0) {
      puVar5 = (undefined8 *)*puVar5;
    }
    lVar4 = FUN_18115a5c0(puVar5);
    *plVar8 = lVar4;
  }
  uVar2 = func_0x000182892df7(_DAT_183823e08,0,0x7fffffff);
  *(uint *)(lVar4 + 0x10) = *(uint *)(lVar4 + 0x10) | 0x800;
  *(undefined4 *)(lVar4 + 0x6c) = uVar2;
  *puVar6 = *puVar6 | 1;
  lVar4 = *plVar8;
  if (lVar4 == 0) {
    puVar3 = puVar7;
    if (lVar1 == 0) {
      puVar3 = (ulonglong *)0x8;
    }
    puVar5 = (undefined8 *)(*puVar3 & 0xfffffffffffffffc);
    if ((*puVar3 & 1) != 0) {
      puVar5 = (undefined8 *)*puVar5;
    }
    lVar4 = FUN_18115a5c0(puVar5);
    plVar8 = (longlong *)(param_1 + 0x1808);
    if (lVar1 == 0) {
      plVar8 = (longlong *)0x38;
    }
    *plVar8 = lVar4;
  }
  *(undefined4 *)(lVar4 + 0x58) = 0;
  *(uint *)(lVar4 + 0x10) = *(uint *)(lVar4 + 0x10) & 0xffffffbf;
  puVar6 = (uint *)(param_1 + 0x17e0);
  if (lVar1 == 0) {
    puVar6 = (uint *)0x10;
  }
  *puVar6 = *puVar6 | 1;
  plVar8 = (longlong *)(param_1 + 0x1808);
  if (lVar1 == 0) {
    plVar8 = (longlong *)0x38;
  }
  lVar4 = *plVar8;
  if (lVar4 == 0) {
    if (lVar1 == 0) {
      puVar7 = (ulonglong *)0x8;
    }
    puVar5 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
    if ((*puVar7 & 1) != 0) {
      puVar5 = (undefined8 *)*puVar5;
    }
    lVar4 = FUN_18115a5c0(puVar5);
    plVar8 = (longlong *)(param_1 + 0x1808);
    if (lVar1 == 0) {
      plVar8 = (longlong *)0x38;
    }
    *plVar8 = lVar4;
  }
  *(undefined4 *)(lVar4 + 0x5c) = 0;
  *(uint *)(lVar4 + 0x10) = *(uint *)(lVar4 + 0x10) & 0xffffff7f;
  puVar6 = (uint *)(param_1 + 0x17e0);
  if (lVar1 == 0) {
    puVar6 = (uint *)0x10;
  }
  *puVar6 = *puVar6 | 1;
  plVar8 = (longlong *)(param_1 + 0x1808);
  if (lVar1 == 0) {
    plVar8 = (longlong *)0x38;
  }
  lVar4 = *plVar8;
  if (lVar4 == 0) {
    puVar7 = (ulonglong *)(param_1 + 0x17d8);
    if (lVar1 == 0) {
      puVar7 = (ulonglong *)0x8;
    }
    puVar5 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
    if ((*puVar7 & 1) != 0) {
      puVar5 = (undefined8 *)*puVar5;
    }
    lVar4 = FUN_18115a5c0(puVar5);
    plVar8 = (longlong *)(param_1 + 0x1808);
    if (lVar1 == 0) {
      plVar8 = (longlong *)0x38;
    }
    *plVar8 = lVar4;
  }
  *(undefined4 *)(lVar4 + 0x60) = 0;
  *(uint *)(lVar4 + 0x10) = *(uint *)(lVar4 + 0x10) & 0xfffffeff;
  puVar6 = (uint *)(param_1 + 0x17e0);
  if (lVar1 == 0) {
    puVar6 = (uint *)0x10;
  }
  *puVar6 = *puVar6 | 1;
  plVar8 = (longlong *)(param_1 + 0x1808);
  if (lVar1 == 0) {
    plVar8 = (longlong *)0x38;
  }
  lVar4 = *plVar8;
  if (lVar4 == 0) {
    puVar7 = (ulonglong *)(param_1 + 0x17d8);
    if (lVar1 == 0) {
      puVar7 = (ulonglong *)0x8;
    }
    puVar5 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
    if ((*puVar7 & 1) != 0) {
      puVar5 = (undefined8 *)*puVar5;
    }
    lVar4 = FUN_18115a5c0(puVar5);
    plVar8 = (longlong *)(param_1 + 0x1808);
    if (lVar1 == 0) {
      plVar8 = (longlong *)0x38;
    }
    *plVar8 = lVar4;
  }
  *(uint *)(lVar4 + 0x10) = *(uint *)(lVar4 + 0x10) | 0x200;
  *(undefined4 *)(lVar4 + 100) = 0;
  return;
}



/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807e0080(longlong *param_1)

{
  longlong *plVar1;
  float fVar2;
  undefined4 uVar3;
  char cVar4;
  int iVar5;
  longlong *plVar6;
  ulonglong *puVar7;
  longlong lVar8;
  longlong lVar9;
  undefined8 uVar10;
  uint uVar11;
  undefined8 *puVar12;
  uint *puVar13;
  undefined4 auStackX_8 [2];
  undefined1 auStack_58 [48];
  
  if (param_1[0x30d] == -0x10e0) {
    return;
  }
  iVar5 = FUN_1807e4b70();
  if (iVar5 == 3) {
    plVar6 = (longlong *)FUN_180e1cb90(param_1[0x30d]);
    param_1[0x2ef] = *plVar6;
    *(undefined4 *)(param_1 + 0x2f0) = 0;
    FUN_180a0e320(auStackX_8,*(undefined4 *)(param_1[2] + 0x38));
    *(undefined4 *)(param_1 + 0x2ee) = auStackX_8[0];
  }
  else if (iVar5 != 2) goto LAB_1807e0141;
  FUN_180a0e320(auStackX_8,*(undefined4 *)(param_1[2] + 0x38));
  *(undefined4 *)((longlong)param_1 + 0x1774) = auStackX_8[0];
LAB_1807e0141:
  plVar1 = param_1 + 0x2f8;
  puVar13 = (uint *)(param_1 + 0x2fc);
  plVar6 = param_1 + 0x301;
  *(undefined4 *)(param_1 + 0x2f9) = *(undefined4 *)(_DAT_183823e00 + 0x44);
  uVar3 = *(undefined4 *)(_DAT_183823e00 + 0x44);
  if (plVar1 == (longlong *)0x0) {
    puVar13 = (uint *)0x10;
  }
  *puVar13 = *puVar13 | 1;
  if (plVar1 == (longlong *)0x0) {
    plVar6 = (longlong *)0x38;
  }
  lVar8 = *plVar6;
  if (lVar8 == 0) {
    puVar7 = (ulonglong *)(param_1 + 0x2fb);
    if (plVar1 == (longlong *)0x0) {
      puVar7 = (ulonglong *)0x8;
    }
    puVar12 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
    if ((*puVar7 & 1) != 0) {
      puVar12 = (undefined8 *)*puVar12;
    }
    lVar8 = FUN_18115a5c0(puVar12);
    *plVar6 = lVar8;
  }
  puVar7 = (ulonglong *)(param_1 + 0x2fb);
  *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) | 0x20;
  *(undefined4 *)(lVar8 + 0x54) = uVar3;
  fVar2 = *(float *)((longlong)param_1 + 0x1724);
  if (fVar2 == 0.0) {
    *puVar13 = *puVar13 | 1;
    lVar8 = *plVar6;
    if (lVar8 == 0) {
      if (plVar1 == (longlong *)0x0) {
        puVar7 = (ulonglong *)0x8;
      }
      puVar12 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
      if ((*puVar7 & 1) != 0) {
        puVar12 = (undefined8 *)*puVar12;
      }
      lVar8 = FUN_18115a5c0(puVar12);
      plVar6 = param_1 + 0x301;
      if (plVar1 == (longlong *)0x0) {
        plVar6 = (longlong *)0x38;
      }
      *plVar6 = lVar8;
    }
    *(undefined4 *)(lVar8 + 0x58) = 0;
    *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) & 0xffffffbf;
  }
  else {
    *puVar13 = *puVar13 | 1;
    lVar8 = *plVar6;
    if (lVar8 == 0) {
      if (plVar1 == (longlong *)0x0) {
        puVar7 = (ulonglong *)0x8;
      }
      puVar12 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
      if ((*puVar7 & 1) != 0) {
        puVar12 = (undefined8 *)*puVar12;
      }
      lVar8 = FUN_18115a5c0(puVar12);
      plVar6 = param_1 + 0x301;
      if (plVar1 == (longlong *)0x0) {
        plVar6 = (longlong *)0x38;
      }
      *plVar6 = lVar8;
    }
    *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) | 0x40;
    *(float *)(lVar8 + 0x58) = fVar2;
  }
  fVar2 = *(float *)(param_1 + 0x2e5);
  puVar13 = (uint *)(param_1 + 0x2fc);
  plVar6 = param_1 + 0x301;
  if (fVar2 == 0.0) {
    if (plVar1 == (longlong *)0x0) {
      puVar13 = (uint *)0x10;
    }
    *puVar13 = *puVar13 | 1;
    if (plVar1 == (longlong *)0x0) {
      plVar6 = (longlong *)0x38;
    }
    lVar8 = *plVar6;
    if (lVar8 == 0) {
      puVar7 = (ulonglong *)(param_1 + 0x2fb);
      if (plVar1 == (longlong *)0x0) {
        puVar7 = (ulonglong *)0x8;
      }
      puVar12 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
      if ((*puVar7 & 1) != 0) {
        puVar12 = (undefined8 *)*puVar12;
      }
      lVar8 = FUN_18115a5c0(puVar12);
      plVar6 = param_1 + 0x301;
      if (plVar1 == (longlong *)0x0) {
        plVar6 = (longlong *)0x38;
      }
      *plVar6 = lVar8;
    }
    *(undefined4 *)(lVar8 + 0x5c) = 0;
    *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) & 0xffffff7f;
  }
  else {
    if (plVar1 == (longlong *)0x0) {
      puVar13 = (uint *)0x10;
    }
    *puVar13 = *puVar13 | 1;
    if (plVar1 == (longlong *)0x0) {
      plVar6 = (longlong *)0x38;
    }
    lVar8 = *plVar6;
    if (lVar8 == 0) {
      puVar7 = (ulonglong *)(param_1 + 0x2fb);
      if (plVar1 == (longlong *)0x0) {
        puVar7 = (ulonglong *)0x8;
      }
      puVar12 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
      if ((*puVar7 & 1) != 0) {
        puVar12 = (undefined8 *)*puVar12;
      }
      lVar8 = FUN_18115a5c0(puVar12);
      plVar6 = param_1 + 0x301;
      if (plVar1 == (longlong *)0x0) {
        plVar6 = (longlong *)0x38;
      }
      *plVar6 = lVar8;
    }
    *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) | 0x80;
    *(float *)(lVar8 + 0x5c) = fVar2;
  }
  fVar2 = *(float *)((longlong)param_1 + 0x172c);
  puVar13 = (uint *)(param_1 + 0x2fc);
  plVar6 = param_1 + 0x301;
  if (fVar2 == 0.0) {
    if (plVar1 == (longlong *)0x0) {
      puVar13 = (uint *)0x10;
    }
    *puVar13 = *puVar13 | 1;
    if (plVar1 == (longlong *)0x0) {
      plVar6 = (longlong *)0x38;
    }
    lVar8 = *plVar6;
    if (lVar8 == 0) {
      puVar7 = (ulonglong *)(param_1 + 0x2fb);
      if (plVar1 == (longlong *)0x0) {
        puVar7 = (ulonglong *)0x8;
      }
      puVar12 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
      if ((*puVar7 & 1) != 0) {
        puVar12 = (undefined8 *)*puVar12;
      }
      lVar8 = FUN_18115a5c0(puVar12);
      plVar6 = param_1 + 0x301;
      if (plVar1 == (longlong *)0x0) {
        plVar6 = (longlong *)0x38;
      }
      *plVar6 = lVar8;
    }
    *(undefined4 *)(lVar8 + 0x60) = 0;
    *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) & 0xfffffeff;
  }
  else {
    if (plVar1 == (longlong *)0x0) {
      puVar13 = (uint *)0x10;
    }
    *puVar13 = *puVar13 | 1;
    if (plVar1 == (longlong *)0x0) {
      plVar6 = (longlong *)0x38;
    }
    lVar8 = *plVar6;
    if (lVar8 == 0) {
      puVar7 = (ulonglong *)(param_1 + 0x2fb);
      if (plVar1 == (longlong *)0x0) {
        puVar7 = (ulonglong *)0x8;
      }
      puVar12 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
      if ((*puVar7 & 1) != 0) {
        puVar12 = (undefined8 *)*puVar12;
      }
      lVar8 = FUN_18115a5c0(puVar12);
      plVar6 = param_1 + 0x301;
      if (plVar1 == (longlong *)0x0) {
        plVar6 = (longlong *)0x38;
      }
      *plVar6 = lVar8;
    }
    *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) | 0x100;
    *(float *)(lVar8 + 0x60) = fVar2;
  }
  func_0x000181102e50(param_1 + 0x306,param_1[0x2e6],1);
  func_0x000181102e50(param_1 + 0x306,param_1[0x2e7],4);
  puVar13 = (uint *)(param_1 + 0x2fc);
  plVar6 = param_1 + 0x301;
  cVar4 = func_0x000180251ef0(param_1 + 0x2f5,&UNK_1829c8cf0);
  if (cVar4 == '\0') {
    if (plVar1 == (longlong *)0x0) {
      puVar13 = (uint *)0x10;
    }
    *puVar13 = *puVar13 | 1;
    if (plVar1 == (longlong *)0x0) {
      plVar6 = (longlong *)0x38;
    }
    if (*plVar6 == 0) {
      puVar7 = (ulonglong *)(param_1 + 0x2fb);
      if (plVar1 == (longlong *)0x0) {
        puVar7 = (ulonglong *)0x8;
      }
      puVar12 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
      if ((*puVar7 & 1) != 0) {
        puVar12 = (undefined8 *)*puVar12;
      }
      lVar8 = FUN_18115a5c0(puVar12);
      plVar6 = param_1 + 0x301;
      if (plVar1 == (longlong *)0x0) {
        plVar6 = (longlong *)0x38;
      }
      *plVar6 = lVar8;
    }
    FUN_18115f290();
  }
  else {
    if (plVar1 == (longlong *)0x0) {
      puVar13 = (uint *)0x10;
    }
    *puVar13 = *puVar13 | 1;
    if (plVar1 == (longlong *)0x0) {
      plVar6 = (longlong *)0x38;
    }
    lVar8 = *plVar6;
    if (lVar8 == 0) {
      puVar7 = (ulonglong *)(param_1 + 0x2fb);
      if (plVar1 == (longlong *)0x0) {
        puVar7 = (ulonglong *)0x8;
      }
      puVar12 = (undefined8 *)(*puVar7 & 0xfffffffffffffffc);
      if ((*puVar7 & 1) != 0) {
        puVar12 = (undefined8 *)*puVar12;
      }
      lVar8 = FUN_18115a5c0(puVar12);
      plVar6 = param_1 + 0x301;
      if (plVar1 == (longlong *)0x0) {
        plVar6 = (longlong *)0x38;
      }
      *plVar6 = lVar8;
    }
    *(uint *)(lVar8 + 0x10) = *(uint *)(lVar8 + 0x10) | 4;
    lVar9 = *(longlong *)(lVar8 + 0x40);
    if (lVar9 == 0) {
      puVar12 = (undefined8 *)(*(ulonglong *)(lVar8 + 8) & 0xfffffffffffffffc);
      if ((*(byte *)(lVar8 + 8) & 1) != 0) {
        puVar12 = (undefined8 *)*puVar12;
      }
      lVar9 = FUN_181ac6520(puVar12);
      *(longlong *)(lVar8 + 0x40) = lVar9;
    }
    fVar2 = *(float *)(param_1 + 0x2f5);
    if (fVar2 == 0.0) {
      *(undefined4 *)(lVar9 + 0x18) = 0;
      *(uint *)(lVar9 + 0x10) = *(uint *)(lVar9 + 0x10) & 0xfffffffe;
      uVar11 = *(uint *)(lVar9 + 0x10);
    }
    else {
      *(uint *)(lVar9 + 0x10) = *(uint *)(lVar9 + 0x10) | 1;
      uVar11 = *(uint *)(lVar9 + 0x10);
      *(float *)(lVar9 + 0x18) = fVar2;
    }
    fVar2 = *(float *)((longlong)param_1 + 0x17ac);
    if (fVar2 == 0.0) {
      uVar11 = uVar11 & 0xfffffffd;
      *(undefined4 *)(lVar9 + 0x1c) = 0;
      *(uint *)(lVar9 + 0x10) = uVar11;
    }
    else {
      uVar11 = uVar11 | 2;
      *(uint *)(lVar9 + 0x10) = uVar11;
      *(float *)(lVar9 + 0x1c) = fVar2;
    }
    fVar2 = *(float *)(param_1 + 0x2f6);
    if (fVar2 == 0.0) {
      *(undefined4 *)(lVar9 + 0x20) = 0;
      *(uint *)(lVar9 + 0x10) = uVar11 & 0xfffffffb;
    }
    else {
      *(uint *)(lVar9 + 0x10) = uVar11 | 4;
      *(float *)(lVar9 + 0x20) = fVar2;
    }
  }
  uVar10 = (**(code **)(*param_1 + 0x5c8))(param_1,auStack_58);
  FUN_18085bca0(plVar1,uVar10);
  return;
}


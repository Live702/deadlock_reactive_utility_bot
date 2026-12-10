
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180c45b60(ulonglong param_1,undefined8 param_2,float param_3,undefined8 param_4,
                  undefined8 param_5,undefined4 param_6,undefined4 param_7,float param_8,
                  undefined8 param_9,undefined4 param_10)

{
  uint uVar1;
  code *pcVar2;
  undefined4 uVar3;
  float fVar4;
  char cVar5;
  int iVar6;
  uint uVar7;
  longlong lVar8;
  undefined8 uVar9;
  longlong *plVar10;
  undefined1 *puVar11;
  undefined1 *puVar12;
  undefined8 unaff_RSI;
  undefined1 *puVar13;
  undefined8 unaff_RDI;
  undefined8 in_R8;
  undefined8 unaff_R12;
  undefined8 unaff_R13;
  undefined8 unaff_R14;
  undefined8 unaff_R15;
  undefined4 uVar14;
  undefined4 uVar15;
  undefined4 unaff_XMM6_Da;
  undefined4 unaff_XMM6_Db;
  undefined4 unaff_XMM6_Dc;
  undefined4 unaff_XMM6_Dd;
  undefined4 unaff_XMM7_Da;
  undefined4 uVar16;
  undefined4 unaff_XMM7_Db;
  undefined4 unaff_XMM7_Dc;
  undefined4 unaff_XMM7_Dd;
  undefined4 unaff_XMM8_Da;
  undefined4 unaff_XMM8_Db;
  undefined4 unaff_XMM8_Dc;
  undefined4 unaff_XMM8_Dd;
  undefined4 unaff_XMM9_Da;
  undefined4 unaff_XMM9_Db;
  undefined4 unaff_XMM9_Dc;
  undefined4 unaff_XMM9_Dd;
  undefined4 unaff_XMM10_Da;
  undefined4 unaff_XMM10_Db;
  undefined4 unaff_XMM10_Dc;
  undefined4 unaff_XMM10_Dd;
  longlong lStackX_10;
  float afStackX_18 [4];
  undefined8 uStack_1cb8;
  undefined4 uStack_1cb0;
  int aiStack_1c98 [4];
  undefined1 *puStack_1c88;
  int iStack_1c80;
  uint uStack_1c7c;
  undefined1 auStack_1c78 [7080];
  undefined8 uStack_d0;
  undefined8 uStack_a8;
  undefined4 uStack_a0;
  undefined4 uStack_78;
  undefined4 uStack_74;
  undefined4 uStack_70;
  float fStack_6c;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  uint uStack_50;
  undefined4 uStack_4c;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined8 uStack_18;
  
  uVar7 = uStack_50;
  if (*(char *)(_DAT_183d4ead8 + 0x58) != '\0') {
    if ((DAT_183d55114 != '\0') || (*(char *)(_DAT_183d4eb18 + 0x58) != '\0')) {
      DAT_183d550dc = 1;
      DAT_183d55114 = '\0';
    }
    uStack_74 = param_6;
    uStack_70 = param_7;
    fStack_6c = param_8;
    uStack_60 = 0;
    uStack_58 = 0;
    uStack_78 = (undefined4)param_1;
    uStack_40 = CONCAT44(param_6,uStack_78);
    uStack_38 = CONCAT44(param_8,param_7);
    uStack_a0 = param_10;
    uStack_a8 = param_5;
    uStack_50 = uStack_50 & 0xffffff00;
    uStack_48 = 0;
    uStack_28 = 0;
    uStack_20 = 0;
    uStack_1c = 0;
    uStack_18 = (undefined *)(CONCAT44(uStack_4c,uVar7) & 0xffffffffffffff00);
    uStack_d0 = 0x180c45c45;
    uStack_68 = param_4;
    uStack_30 = param_4;
    FUN_180c18610(_DAT_183d4d1d0,0,in_R8,&uStack_40);
    return;
  }
  uStack_18 = &UNK_180c45e6a;
  afStackX_18[0] = param_3;
  lVar8 = FUN_1828cd6e0();
  uVar3 = param_7;
  uVar15 = param_6;
  lVar8 = -lVar8;
  *(undefined8 *)((longlong)register0x00000020 + lVar8 + 0x1d70) = unaff_RSI;
  *(undefined8 *)((longlong)register0x00000020 + lVar8 + 0x1d78) = unaff_RDI;
  *(undefined8 *)((longlong)register0x00000020 + lVar8 + 0x1d88) = unaff_R12;
  *(undefined8 *)((longlong)register0x00000020 + lVar8 + 0x1d50) = unaff_R13;
  *(undefined8 *)((longlong)register0x00000020 + lVar8 + 0x1d48) = unaff_R14;
  *(undefined8 *)((longlong)register0x00000020 + lVar8 + 0x1d40) = unaff_R15;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d20) = unaff_XMM7_Da;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d24) = unaff_XMM7_Db;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d28) = unaff_XMM7_Dc;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d2c) = unaff_XMM7_Dd;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d10) = unaff_XMM8_Da;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d14) = unaff_XMM8_Db;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d18) = unaff_XMM8_Dc;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d1c) = unaff_XMM8_Dd;
  *(undefined **)((longlong)afStackX_18 + lVar8 + 0x48) = &UNK_1829c9480;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d00) = unaff_XMM9_Da;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d04) = unaff_XMM9_Db;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d08) = unaff_XMM9_Dc;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1d0c) = unaff_XMM9_Dd;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1cf0) = unaff_XMM10_Da;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1cf4) = unaff_XMM10_Db;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1cf8) = unaff_XMM10_Dc;
  *(undefined4 *)((longlong)register0x00000020 + lVar8 + 0x1cfc) = unaff_XMM10_Dd;
  *(longlong *)((longlong)afStackX_18 + lVar8 + -8) = (longlong)afStackX_18 + lVar8 + 0x48;
  *(undefined8 *)((longlong)afStackX_18 + lVar8 + 0x50) = 0;
  *(undefined **)((longlong)&uStack_18 + lVar8) = &UNK_180c45f35;
  FUN_180c4a840(0,param_4,uVar15,uVar3);
  puVar12 = (undefined1 *)((longlong)register0x00000020 + lVar8 + -0x10);
  puStack_1c88 = (undefined1 *)0x0;
  iStack_1c80 = 0x40;
  uStack_1c7c = 0x80000000;
  if (((ulonglong)&puStack_1c88 & 0xf) != 0) {
    *(undefined **)((longlong)&uStack_18 + lVar8) = &UNK_180c45f54;
    func_0x0001828adb10();
    puVar12 = (undefined1 *)((longlong)register0x00000020 + lVar8 + -0x10);
  }
  uVar15 = _DAT_1829c8cb8;
  uVar16 = (undefined4)_DAT_1829c8cb0;
  puVar12[0x30] = 1;
  *(int **)(puVar12 + 0x28) = aiStack_1c98;
  aiStack_1c98[0] = 0;
  *(undefined4 *)(puVar12 + 0x20) = 1;
  uStack_1cb8 = _DAT_1829c8cb0;
  uVar9 = uStack_1cb8;
  uStack_1cb8._4_4_ = (undefined4)((ulonglong)_DAT_1829c8cb0 >> 0x20);
  uVar3 = uStack_1cb8._4_4_;
  *(undefined4 *)(puVar12 + 0x40) = uVar16;
  puVar12[0x68] = 0.0 < param_3;
  *(undefined4 *)(puVar12 + 0x44) = uStack_1cb8._4_4_;
  *(undefined4 *)(puVar12 + 0x48) = _DAT_1829c8cb8;
  *(float *)(puVar12 + 0x4c) = param_3;
  *(undefined **)(puVar12 + -8) = &UNK_180c45fd3;
  uStack_1cb8 = uVar9;
  puStack_1c88 = auStack_1c78;
  FUN_181c50ad0(_DAT_183810010,puVar12 + 0x40,param_2,puVar12 + 0x70);
  if ((DAT_183d55114 != '\0') || (*(char *)(_DAT_183d4eb18 + 0x58) != '\0')) {
    *(undefined4 *)(puVar12 + 0x1d40) = unaff_XMM6_Da;
    *(undefined4 *)(puVar12 + 0x1d44) = unaff_XMM6_Db;
    *(undefined4 *)(puVar12 + 0x1d48) = unaff_XMM6_Dc;
    *(undefined4 *)(puVar12 + 0x1d4c) = unaff_XMM6_Dd;
    *(undefined **)(puVar12 + -8) = &UNK_180c46001;
    uVar14 = func_0x00018026b910(0x183d4eb00);
    *(undefined **)(puVar12 + -8) = &UNK_180c4601f;
    uVar9 = FUN_1803a85c0(&uStack_1cb8,param_2,&UNK_1829c8cf0,_DAT_1829d7354);
    *(undefined4 *)(puVar12 + 0x38) = uVar14;
    puVar12[0x30] = 1;
    *(undefined4 *)(puVar12 + 0x28) = 0xff;
    *(undefined4 *)(puVar12 + 0x40) = uVar16;
    *(undefined4 *)(puVar12 + 0x44) = uVar3;
    *(undefined4 *)(puVar12 + 0x48) = uVar15;
    *(float *)(puVar12 + 0x4c) = param_3;
    puVar12[0x68] = 0.0 < param_3;
    *(undefined4 *)(puVar12 + 0x20) = 0xff;
    *(undefined **)(puVar12 + -8) = &UNK_180c4606f;
    FUN_181db7fc0(puVar12 + 0x40,uVar9,0xff);
    DAT_183d55114 = '\0';
  }
  fVar4 = param_8;
  uVar9 = CONCAT44(param_5._4_4_,(undefined4)param_5);
  puVar13 = puStack_1c88 + (longlong)aiStack_1c98[0] * 0x70;
  for (puVar11 = puStack_1c88; puVar11 != puVar13; puVar11 = puVar11 + 0x70) {
    uVar7 = *(uint *)(puVar11 + 0x18);
    if ((uVar7 != 0xffffffff) && (_DAT_1839cbf50 != 0)) {
      if ((uVar7 == 0xfffffffe) ||
         ((lVar8 = *(longlong *)(_DAT_1839cbf50 + (ulonglong)((uVar7 & 0x7fff) >> 9) * 8),
          lVar8 == 0 ||
          (plVar10 = (longlong *)((ulonglong)(uVar7 & 0x1ff) * 0x70 + lVar8),
          plVar10 == (longlong *)0x0)))) {
        plVar10 = (longlong *)0x0;
      }
      else if (*(uint *)(plVar10 + 2) != uVar7) {
        plVar10 = (longlong *)0x0;
      }
      if ((plVar10 != (longlong *)0x0) && (lVar8 = *plVar10, lVar8 != 0)) {
        *(undefined **)(puVar12 + -8) = &UNK_180c46130;
        iVar6 = func_0x000180e1ef70(lVar8);
        if (iVar6 == 0) {
          *(undefined **)(puVar12 + -8) = &UNK_180c46149;
          cVar5 = FUN_180c3e5c0(param_1 & 0xffffffff,param_7,lVar8);
          if (cVar5 != '\0') {
            *(undefined **)(puVar12 + -8) = &UNK_180c4615f;
            param_8 = (float)FUN_180c474f0(param_2,lVar8,0);
            if (param_8 <= param_3) {
              *(undefined **)(puVar12 + -8) = &UNK_180c4617f;
              cVar5 = FUN_180c39800(param_2,lVar8,fVar4);
              if (cVar5 != '\0') {
                param_5._0_4_ = 0;
                *(undefined **)(puVar12 + -8) = &UNK_180c461a0;
                uVar15 = func_0x000180246860(&param_5,&param_8);
                lVar8 = *(longlong *)(lVar8 + 0x10);
                if (lVar8 == 0) {
                  uVar7 = 0xffffffff;
                }
                else {
                  uVar1 = *(uint *)(lVar8 + 0x10);
                  uVar7 = 0x7fff;
                  if (uVar1 != 0xffffffff) {
                    uVar7 = uVar1 & 0x7fff;
                  }
                  uVar7 = ((uVar1 >> 0xf) - (*(uint *)(lVar8 + 0x30) & 1)) * 0x8000 | uVar7;
                }
                uStack_1cb8 = CONCAT44(uVar15,uVar7);
                uStack_1cb0 = 0;
                *(undefined **)(puVar12 + -8) = &UNK_180c461f7;
                FUN_180c10810(uVar9,&uStack_1cb8);
              }
            }
          }
        }
      }
    }
  }
  if (fVar4 == 9.80909e-45) {
    *(undefined **)(puVar12 + -8) = &UNK_180c4623d;
    param_8 = (float)func_0x00018026b910(0x183d4eb40);
    *(undefined **)(puVar12 + -8) = &UNK_180c46258;
    uVar15 = func_0x0001802468c0(&param_8,afStackX_18);
    *(undefined **)(puVar12 + -8) = &UNK_180c46266;
    FUN_180c3e9b0(param_2,uVar15,uVar9);
  }
  aiStack_1c98[0] = 0;
  if ((-1 < iStack_1c80) && (puStack_1c88 != auStack_1c78)) {
    if ((puStack_1c88 != (undefined1 *)0x0) && ((uStack_1c7c & 0xc0000000) == 0)) {
      plVar10 = *(longlong **)g_pMemAlloc_exref;
      pcVar2 = *(code **)(*plVar10 + 0x18);
      *(undefined **)(puVar12 + -8) = &UNK_180c462b5;
      (*pcVar2)(plVar10,puStack_1c88);
    }
    uStack_1c7c = uStack_1c7c & 0x3fffffff | 0x80000000;
    iStack_1c80 = 0x40;
    puStack_1c88 = auStack_1c78;
  }
  if (((uStack_1c7c & 0xc0000000) == 0) && (puStack_1c88 != (undefined1 *)0x0)) {
    plVar10 = *(longlong **)g_pMemAlloc_exref;
    pcVar2 = *(code **)(*plVar10 + 0x18);
    *(undefined **)(puVar12 + -8) = &UNK_180c462f7;
    (*pcVar2)(plVar10,puStack_1c88);
  }
  return;
}


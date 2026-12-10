
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f35a0(longlong param_1)

{
  int iVar1;
  int iVar2;
  int iVar3;
  longlong *plVar4;
  ulonglong uVar5;
  bool bVar6;
  double dVar7;
  undefined4 uVar8;
  char cVar9;
  byte bVar10;
  char cVar11;
  undefined4 uVar12;
  undefined8 in_RAX;
  ulonglong uVar13;
  undefined2 *puVar14;
  undefined4 extraout_var;
  undefined4 extraout_var_00;
  undefined4 extraout_var_01;
  undefined4 extraout_var_02;
  undefined4 extraout_var_03;
  undefined *puVar15;
  undefined4 extraout_var_04;
  undefined *puVar16;
  undefined8 uVar17;
  longlong lVar18;
  longlong lVar19;
  longlong lVar20;
  longlong *plVar21;
  longlong lVar22;
  undefined8 *puVar23;
  undefined8 *puVar24;
  longlong lVar25;
  undefined8 *puVar26;
  bool bVar27;
  float fVar28;
  byte bStackX_8;
  undefined8 uStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined8 uStack_160;
  undefined1 auStack_158 [4];
  undefined1 auStack_154 [4];
  undefined4 auStack_150 [2];
  undefined *puStack_148;
  undefined8 uStack_140;
  undefined *puStack_138;
  longlong lStack_130;
  longlong lStack_128;
  longlong lStack_120;
  longlong lStack_118;
  longlong lStack_110;
  undefined8 *puStack_108;
  longlong lStack_100;
  longlong lStack_f8;
  undefined1 auStack_f0 [8];
  longlong alStack_e8 [2];
  undefined4 uStack_d8;
  undefined4 uStack_d4;
  undefined4 uStack_d0;
  undefined4 uStack_cc;
  undefined *puStack_c8;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined2 uStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined2 uStack_70;
  
  lVar20 = _DAT_183c325a0;
  _DAT_183bca8e8 = 0;
  uVar13 = rdtsc();
  _DAT_183bca8e0 =
       CONCAT44((int)((ulonglong)in_RAX >> 0x20),(int)uVar13) | uVar13 & 0xffffffff00000000;
  plVar4 = *(longlong **)(param_1 + 0x38);
  iVar1 = *(int *)(_DAT_1842fb7b8 + 0x58);
  FUN_180617090(plVar4[0x1c0]);
  uVar13 = FUN_18291b7a0(0x183c32850,0,0x230);
  dVar7 = _DAT_1829d7378;
  uVar13 = uVar13 & 0xffffffffffffff00;
  _DAT_183c32570 = 0;
  bStackX_8 = 0;
  bVar6 = true;
  puStack_108 = (undefined8 *)0x183c32850;
  do {
    puVar26 = puStack_108;
    if ((char)uVar13 != '\0') break;
    if ((*(longlong *)(param_1 + 0x60) != 0) && (*(int *)(param_1 + 0x4c) == 3)) {
      FUN_1806f4250(param_1);
      uVar13 = FUN_1805f4480(plVar4,_DAT_183bcac98);
      if ((char)uVar13 != '\0') {
        func_0x0001805e23c0(plVar4,_DAT_183bcac94);
        puStack_138 = &UNK_182b20590;
        uStack_140 = 0x34c;
        puStack_148 = &UNK_182b20500;
        puStack_c8 = &UNK_182b20590;
        uStack_d8 = 0x82b20500;
        uStack_d4 = 1;
        uStack_d0 = 0x34c;
        uStack_cc = 0;
        uVar13 = (**(code **)(*plVar4 + 0xd50))(plVar4,_DAT_183bcac98,&uStack_d8);
      }
      if ((DAT_183bcad50 & 2) != 0) {
        *(int *)(plVar4 + 0x224) = (int)plVar4[0x224] + 1;
        break;
      }
    }
    iVar3 = _DAT_183c32570;
    lVar25 = (longlong)_DAT_183c32570;
    _DAT_183c32570 = _DAT_183c32570 + 1;
    if (((int)plVar4[0x188] == 0) || ((int)plVar4[0x188] == (int)plVar4[0x189])) {
      bVar27 = false;
    }
    else {
      bVar27 = true;
    }
    puVar14 = (undefined2 *)(**(code **)(*plVar4 + 0xd58))(plVar4,auStack_158);
    uStack_70 = *puVar14;
    uStack_90 = 0;
    uStack_88 = 0;
    uStack_80 = 0;
    uStack_78 = 0;
    lVar22 = lVar20;
    if ((((*(longlong *)(param_1 + 0x60) != 0) &&
         ((*(int *)(param_1 + 0x48) == *(int *)(*(longlong *)(param_1 + 0x60) + 0x10) ||
          (*(char *)(param_1 + 0x5b) != '\0')))) ||
        (cVar9 = FUN_1805f8950(plVar4,1,&uStack_90), cVar9 == '\0')) || (bVar27)) {
      bVar10 = FUN_1805f4480(plVar4,_DAT_183bcac98);
      cVar9 = FUN_1805f4480(plVar4,_DAT_183bcac94);
      *(byte *)(param_1 + 0x5a) = bVar10 ^ 1;
      if (cVar9 == '\0') {
        uVar17 = 0;
        if (bVar10 == 0) {
          uVar17 = 1;
        }
      }
      else {
        uVar17 = 2;
      }
      if (*(longlong **)(param_1 + 0x60) == (longlong *)0x0) {
        lStack_130 = _DAT_183c325a0;
      }
      else {
        lStack_130 = **(longlong **)(param_1 + 0x60);
      }
      (**(code **)(*plVar4 + 0xc10))(plVar4,uVar17,&lStack_130,&uStack_90);
      lVar19 = _DAT_183c325a0;
      if (((cVar9 == '\0') || (*(short *)(param_1 + 0x58) == 0x20)) ||
         ((int)plVar4[0x188] != (int)plVar4[0x189])) {
        cVar9 = '\0';
      }
      else {
        cVar9 = '\x01';
      }
      lVar18 = *(longlong *)(param_1 + 0x60);
      iVar2 = *(int *)(param_1 + 0x48);
      if (((lVar18 != 0) && (-1 < iVar2)) &&
         ((iVar2 < *(int *)(lVar18 + 0x10) &&
          (lVar18 = (longlong)iVar2 * 0x30 + *(longlong *)(lVar18 + 8), lVar18 != 0)))) {
        FUN_18060a330(*(undefined8 *)(param_1 + 0x38),lVar18,2);
        func_0x000180607a20(*(undefined8 *)(param_1 + 0x38));
      }
      lStack_100 = lVar19;
      (**(code **)(**(longlong **)(param_1 + 0x38) + 0xcb0))
                (*(longlong **)(param_1 + 0x38),&lStack_100,cVar9);
      (**(code **)(**(longlong **)(param_1 + 0x38) + 0xd60))();
      lVar19 = *(longlong *)(param_1 + 0x38);
      if (((*(char *)(lVar19 + 0xd31) == '\0') && (*(char *)(lVar19 + 0xd32) == '\0')) ||
         (*(char *)(lVar19 + 0xd48) != '\0')) {
        uStack_b8 = 0;
        uStack_b0 = 0;
        uStack_98 = 0xffff;
        uStack_a8 = 0;
        uStack_a0 = 0;
        FUN_1805de790(lVar19,0,&uStack_b8);
        if (*(char *)(_DAT_183c32840 + 0x58) == '\0') {
          FUN_180609830(*(undefined8 *)(param_1 + 0x38),&uStack_b8);
        }
        else {
          FUN_180609cb0();
        }
      }
      cVar11 = FUN_180614830(plVar4);
      if (cVar11 != '\0') {
        uVar12 = (**(code **)(*plVar4 + 0xcf8))(plVar4);
        uStack_140 = 0x3a5;
        puStack_148 = &UNK_182b20500;
        puStack_138 = &UNK_182b20590;
        puStack_c8 = &UNK_182b20590;
        uStack_d8 = 0x82b20500;
        uStack_d4 = 1;
        uStack_d0 = 0x3a5;
        uStack_cc = 0;
        FUN_180613010(plVar4,uVar12,&uStack_d8);
      }
      if (cVar9 == '\0') {
        FUN_1805f7090(plVar4,(int)plVar4[0x189]);
        lVar19 = lVar25 * 0x38;
        *(undefined4 *)(lVar19 + 0x183c32860) = 0;
        uVar13 = rdtsc();
        lStack_120 = 0;
        *(ulonglong *)(lVar19 + 0x183c32858) =
             CONCAT44(extraout_var_00,(int)uVar13) | uVar13 & 0xffffffff00000000;
        uStack_178 = 0;
        uStack_170 = 0;
        *(undefined2 *)(param_1 + 0xc0) = 1;
        FUN_1805f2cd0(*(undefined8 *)(param_1 + 0x38),&lStack_120,&uStack_178,&uStack_170);
        *(undefined2 *)(param_1 + 0xc0) = 0;
        uVar13 = rdtsc();
        *(ulonglong *)(lVar19 + 0x183c32858) =
             (CONCAT44(extraout_var_01,(int)uVar13) | uVar13 & 0xffffffff00000000) -
             *(longlong *)(lVar19 + 0x183c32858);
        if (lStack_120 != 0) {
          puVar24 = &uStack_160;
          puVar23 = &uStack_168;
          lVar19 = lStack_120;
          goto LAB_1806f3a9a;
        }
      }
      else {
        uVar17 = func_0x000180e1fe20(plVar4,0x100000000);
        if ((char)uVar17 != '\0') {
          uVar17 = FUN_180622270(plVar4,1,&UNK_182b205a8);
        }
        lVar19 = lVar25 * 0x38;
        *(undefined4 *)(lVar19 + 0x183c32860) = 0;
        uVar13 = rdtsc();
        lStack_128 = 0;
        *(ulonglong *)(lVar19 + 0x183c32858) =
             CONCAT44((int)((ulonglong)uVar17 >> 0x20),(int)uVar13) | uVar13 & 0xffffffff00000000;
        *(undefined2 *)(param_1 + 0xc0) = 1;
        uStack_170 = 0;
        uStack_178 = 0;
        FUN_1805f0510(*(undefined8 *)(param_1 + 0x38),&lStack_128,&uStack_170,&uStack_178);
        *(undefined2 *)(param_1 + 0xc0) = 0;
        uVar13 = rdtsc();
        *(ulonglong *)(lVar19 + 0x183c32858) =
             (CONCAT44(extraout_var,(int)uVar13) | uVar13 & 0xffffffff00000000) -
             *(longlong *)(lVar19 + 0x183c32858);
        if (lStack_128 != 0) {
          puVar24 = &uStack_168;
          puVar23 = &uStack_160;
          lVar19 = lStack_128;
LAB_1806f3a9a:
          uStack_168 = uStack_178;
          uStack_160 = uStack_170;
          FUN_1806ef5c0(param_1,lVar19,puVar23,puVar24,1);
        }
      }
      if ((*(longlong **)(param_1 + 0x60) != (longlong *)0x0) &&
         (lVar22 = **(longlong **)(param_1 + 0x60), lVar20 != _DAT_183c325a0)) {
        bVar27 = lVar20 == lVar22;
        lVar22 = lVar20;
        if (bVar27) {
          bStackX_8 = 1;
          FUN_180a0e320(auStack_154,*(undefined4 *)(plVar4[2] + 0x38));
          fVar28 = (float)func_0x00018026efc0(auStack_154);
          uVar12 = *(undefined4 *)(_DAT_183823e00 + 0x44);
          puVar15 = &UNK_1829c0fa6;
          if ((undefined *)**(undefined8 **)(param_1 + 0x60) != (undefined *)0x0) {
            puVar15 = (undefined *)**(undefined8 **)(param_1 + 0x60);
          }
          FUN_1824dc580(plVar4,auStack_150);
          uVar8 = auStack_150[0];
          uVar17 = func_0x0001824bdcb0(plVar4[2]);
          FUN_1806296d0(_DAT_183c32848,plVar4,&UNK_182b205c0,uVar17,uVar8,puVar15,uVar12,
                        (double)fVar28);
          puVar26 = puStack_108;
        }
      }
    }
    lVar20 = lVar22;
    if (*(longlong *)(param_1 + 0x60) == 0) {
      lStack_f8 = _DAT_183c325a0;
      (**(code **)(**(longlong **)(param_1 + 0x38) + 0xcb0))
                (*(longlong **)(param_1 + 0x38),&lStack_f8,0);
      (**(code **)(**(longlong **)(param_1 + 0x38) + 0xd60))();
      lVar20 = lVar25 * 0x38;
      *(undefined4 *)(lVar20 + 0x183c32860) = 0;
      uVar13 = rdtsc();
      lStack_118 = 0;
      *(ulonglong *)(lVar20 + 0x183c32858) =
           CONCAT44(extraout_var_02,(int)uVar13) | uVar13 & 0xffffffff00000000;
      uStack_178 = 0;
      uStack_170 = 0;
      *(undefined2 *)(param_1 + 0xc0) = 1;
      FUN_1805f2cd0(*(undefined8 *)(param_1 + 0x38),&lStack_118,&uStack_178,&uStack_170);
      *(undefined2 *)(param_1 + 0xc0) = 0;
      uVar13 = rdtsc();
      *(ulonglong *)(lVar20 + 0x183c32858) =
           (CONCAT44(extraout_var_03,(int)uVar13) | uVar13 & 0xffffffff00000000) -
           *(longlong *)(lVar20 + 0x183c32858);
      if (lStack_118 != 0) {
        uStack_160 = uStack_170;
        uStack_168 = uStack_178;
        FUN_1806ef5c0(param_1,lStack_118,&uStack_168,&uStack_160,1);
      }
      if (*(longlong **)(param_1 + 0x60) == (longlong *)0x0) {
        lVar20 = _DAT_183c325a0;
      }
      else {
        lVar20 = **(longlong **)(param_1 + 0x60);
      }
    }
    (**(code **)(*plVar4 + 0xc98))(plVar4);
    if ((*(longlong *)(param_1 + 0x60) == 0) ||
       (*(int *)(*(longlong *)(param_1 + 0x60) + 0x10) == 0)) {
      uVar13 = FUN_180622270(plVar4,1,&UNK_182b20618);
      break;
    }
    uVar13 = plVar4[2];
    if ((*(uint *)(uVar13 + 0x30) >> 9 & 1) != 0) break;
    if ((*(char *)(_DAT_183c32830 + 0x58) != '\0') && (lVar20 != _DAT_183c325a0)) {
      uVar13 = FUN_1805ed990(plVar4,0);
      break;
    }
    if (*(int *)(param_1 + 0x4c) == 0) {
      FUN_1806ee210(param_1,iVar3,iVar1 != 0);
    }
    if ((*(int *)(param_1 + 0x4c) == 3) || (*(int *)(param_1 + 0x4c) == 0)) {
LAB_1806f3e67:
      uVar13 = (ulonglong)bStackX_8;
    }
    else {
      uVar17 = FUN_1805f4480(plVar4,_DAT_183bcac94);
      if ((char)uVar17 == '\0') {
        lVar22 = *(longlong *)(param_1 + 0x60);
        iVar3 = *(int *)(param_1 + 0x48);
        puVar15 = (undefined *)(longlong)iVar3;
        if (((lVar22 == 0) || (iVar3 < 0)) || (*(int *)(lVar22 + 0x10) <= iVar3)) {
          plVar21 = (longlong *)0x0;
        }
        else {
          plVar21 = (longlong *)((longlong)puVar15 * 0x30 + *(longlong *)(lVar22 + 8));
        }
        if (iVar1 == 0) {
          puVar16 = &UNK_182b204b8;
        }
        else {
          puVar15 = (undefined *)*plVar21;
          puVar16 = &UNK_1829c0fa6;
          if (puVar15 != (undefined *)0x0) {
            puVar16 = puVar15;
          }
        }
        lVar25 = lVar25 * 0x38;
        *puVar26 = puVar16;
        *(undefined4 *)(lVar25 + 0x183c32880) = 0;
        uVar13 = rdtsc();
        *(ulonglong *)(lVar25 + 0x183c32878) =
             CONCAT44((int)((ulonglong)puVar15 >> 0x20),(int)uVar13) | uVar13 & 0xffffffff00000000;
        if (bVar6) {
          func_0x0001805e2910(plVar4);
          bVar6 = false;
        }
        FUN_180e086c0(auStack_f0,plVar4);
        func_0x0001824d7bc0(_DAT_1842edd00,1);
        FUN_18060a330(plVar4,plVar21,1);
        func_0x0001824d7bc0(_DAT_1842edd00,0);
        func_0x000180e09110(auStack_f0);
        uVar13 = rdtsc();
        *(ulonglong *)(lVar25 + 0x183c32878) =
             (CONCAT44(extraout_var_04,(int)uVar13) | uVar13 & 0xffffffff00000000) -
             *(longlong *)(lVar25 + 0x183c32878);
        uVar13 = Plat_CPUTickFrequency();
        alStack_e8[0] = *plVar21;
        if (*(longlong **)(param_1 + 0x60) == (longlong *)0x0) {
          lStack_110 = _DAT_183c325a0;
        }
        else {
          lStack_110 = **(longlong **)(param_1 + 0x60);
        }
        uVar17 = FUN_180613c20(plVar4,&lStack_110,alStack_e8,
                               (double)*(ulonglong *)(lVar25 + 0x183c32878) *
                               (dVar7 / (double)uVar13));
        if (*(int *)(param_1 + 0x4c) == 3) goto LAB_1806f3e67;
      }
      uVar13 = CONCAT71((int7)((ulonglong)uVar17 >> 8),1);
      bStackX_8 = 1;
    }
    puStack_108 = puVar26 + 7;
  } while ((longlong)puStack_108 < 0x183c32a80);
  uVar5 = rdtsc();
  _DAT_183bca8e0 =
       (CONCAT44((int)(uVar13 >> 0x20),(int)uVar5) | uVar5 & 0xffffffff00000000) - _DAT_183bca8e0;
  return;
}


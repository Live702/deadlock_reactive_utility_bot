
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180d35440(longlong *param_1,int *param_2)

{
  undefined4 *puVar1;
  int iVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  char cVar5;
  byte bVar6;
  int iVar7;
  ulonglong uVar8;
  undefined *puVar9;
  undefined8 uVar10;
  float *pfVar11;
  undefined8 *puVar12;
  longlong lVar13;
  undefined *puVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  uint uVar18;
  undefined8 *puVar19;
  undefined8 *puVar20;
  longlong lVar21;
  undefined8 *puVar22;
  undefined8 *puVar23;
  longlong lVar24;
  longlong lVar25;
  longlong unaff_GS_OFFSET;
  undefined4 uVar26;
  undefined4 uVar27;
  undefined4 uVar28;
  undefined4 uVar29;
  undefined4 uVar30;
  undefined4 uVar31;
  undefined4 uVar32;
  undefined4 uVar33;
  float fVar34;
  float fVar35;
  undefined1 auStackX_10 [2];
  undefined1 auStackX_12 [6];
  int aiStack_48 [2];
  longlong *plStack_40;
  undefined8 uStack_38;
  float fStack_30;
  undefined4 uStack_2c;
  
  func_0x00018061f120(auStackX_10,param_1);
  FUN_18062da90(auStackX_10,&uStack_38);
  plStack_40 = (longlong *)CONCAT44(uStack_2c,fStack_30);
  uVar8 = (ulonglong)__tls_index;
  lVar21 = *(longlong *)(unaff_GS_OFFSET + 0x58);
  aiStack_48[0] = (int)uStack_38;
  while (aiStack_48[0] != -1) {
    if ((*(int *)(*(longlong *)(lVar21 + uVar8 * 8) + 0x4b48) < _DAT_183d82700) &&
       (FUN_1828cd2bc(&DAT_183d82700), _DAT_183d82700 == -1)) {
      _DAT_183d826f0 = &UNK_182b123d0;
      _DAT_183d826f8 = 0xffffffff;
      FUN_1828cd6b8(&UNK_1829492b0);
      FUN_1828cd250(&DAT_183d82700);
    }
    if (plStack_40 == (longlong *)0x0) {
      puVar14 = &DAT_183d826f0;
    }
    else {
      puVar9 = (undefined *)(**(code **)(*plStack_40 + 0x118))(plStack_40,aiStack_48[0]);
      puVar14 = &DAT_183d826f0;
      if (puVar9 != (undefined *)0x0) {
        puVar14 = puVar9;
      }
    }
    uVar10 = func_0x00018061f530(puVar14);
    pfVar11 = (float *)FUN_180e1cb90(uVar10);
    puVar12 = (undefined8 *)FUN_180e1cb90(param_1);
    fVar34 = *pfVar11 - (float)*puVar12;
    fVar35 = pfVar11[1] - (float)((ulonglong)*puVar12 >> 0x20);
    fStack_30 = fVar35 * fVar35 + fVar34 * fVar34 +
                (pfVar11[2] - *(float *)(puVar12 + 1)) * (pfVar11[2] - *(float *)(puVar12 + 1));
    uStack_38 = uVar10;
    uStack_2c = (**(code **)(*param_1 + 0x1058))(param_1,uVar10);
    iVar2 = *param_2;
    if ((iVar2 == param_2[4]) && ((param_2[5] & 0x40000000U) == 0)) {
      if (0x7ffffffe < param_2[4]) {
        UtlVectorMemory_FailedAllocation(param_2[4],1);
      }
      uVar18 = param_2[4] + 1;
      iVar7 = UtlVectorMemory_CalcNewAllocationCount(param_2[4],param_2[5] & 0x3fffffff,uVar18,0x10)
      ;
      if (iVar7 < (int)uVar18) {
        if ((iVar7 == 0) && (0x7fffffff < uVar18)) {
          iVar7 = -1;
        }
        else {
          do {
            iVar7 = (int)(iVar7 + uVar18) / 2;
          } while (iVar7 < (int)uVar18);
        }
      }
      uVar10 = UtlVectorMemory_Alloc
                         (*(undefined8 *)(param_2 + 2),(param_2[5] & 0xc0000000U) == 0,
                          (longlong)iVar7 << 4,(longlong)param_2[4] << 4);
      *(undefined8 *)(param_2 + 2) = uVar10;
      if ((param_2[5] & 0xc0000000U) != 0) {
        param_2[5] = param_2[5] & 0x3fffffff;
      }
      param_2[4] = iVar7;
    }
    *param_2 = *param_2 + 1;
    puVar1 = (undefined4 *)(*(longlong *)(param_2 + 2) + (longlong)iVar2 * 0x10);
    *puVar1 = (int)uStack_38;
    puVar1[1] = uStack_38._4_4_;
    puVar1[2] = fStack_30;
    puVar1[3] = uStack_2c;
    FUN_18061f590(aiStack_48);
  }
  lVar21 = (longlong)*param_2;
  puVar12 = *(undefined8 **)(param_2 + 2);
  uVar8 = (longlong)(puVar12 + lVar21 * 2) - (longlong)puVar12;
  aiStack_48[0] = -1;
  puVar16 = puVar12 + lVar21 * 2;
joined_r0x000180d27a95:
  if ((longlong)(uVar8 & 0xfffffffffffffff0) < 0x201) {
    if ((puVar12 != puVar16) && (puVar17 = puVar12 + 2, puVar17 != puVar16)) {
      lVar21 = 0x10;
      puVar15 = puVar17;
      do {
        uVar27 = *(undefined4 *)puVar15;
        uVar29 = *(undefined4 *)((longlong)puVar15 + 4);
        uStack_38 = *puVar15;
        uVar31 = *(undefined4 *)(puVar15 + 1);
        uVar33 = *(undefined4 *)((longlong)puVar15 + 0xc);
        puVar22 = puVar15;
        uVar26 = uVar27;
        uVar28 = uVar29;
        uVar30 = uVar31;
        uVar32 = uVar33;
        fStack_30 = (float)uVar31;
        uStack_2c = uVar33;
        cVar5 = func_0x000180d295d0(auStackX_10 + -8,&uStack_38,puVar12);
        if (cVar5 == '\0') {
          puVar20 = (undefined8 *)((longlong)puVar12 + lVar21 + -0x10);
          cVar5 = func_0x000180d295d0(auStackX_10 + -8,&uStack_38);
          while (puVar23 = puVar20, cVar5 != '\0') {
            uVar27 = *(undefined4 *)((longlong)puVar23 + 4);
            uVar29 = *(undefined4 *)(puVar23 + 1);
            uVar31 = *(undefined4 *)((longlong)puVar23 + 0xc);
            *(undefined4 *)puVar22 = *(undefined4 *)puVar23;
            *(undefined4 *)((longlong)puVar22 + 4) = uVar27;
            *(undefined4 *)(puVar22 + 1) = uVar29;
            *(undefined4 *)((longlong)puVar22 + 0xc) = uVar31;
            puVar20 = puVar23 + -2;
            cVar5 = func_0x000180d295d0(auStackX_10 + -8,&uStack_38);
            puVar22 = puVar23;
          }
          *(undefined4 *)puVar22 = uVar26;
          *(undefined4 *)((longlong)puVar22 + 4) = uVar28;
          *(undefined4 *)(puVar22 + 1) = uVar30;
          *(undefined4 *)((longlong)puVar22 + 0xc) = uVar32;
        }
        else {
          FUN_18291b100(puVar17,puVar12,lVar21);
          *(undefined4 *)puVar12 = uVar27;
          *(undefined4 *)((longlong)puVar12 + 4) = uVar29;
          *(undefined4 *)(puVar12 + 1) = uVar31;
          *(undefined4 *)((longlong)puVar12 + 0xc) = uVar33;
        }
        puVar15 = puVar15 + 2;
        lVar21 = lVar21 + 0x10;
      } while (puVar15 != puVar16);
    }
  }
  else {
    lVar25 = (longlong)puVar16 - (longlong)puVar12 >> 5;
    if (0 < lVar21) {
      puVar15 = puVar12 + lVar25 * 2;
      FUN_180d270a0(puVar12,puVar15,puVar16 + -2,auStackX_10[0]);
      puVar17 = puVar15;
      while (puVar22 = puVar17, puVar12 < puVar22) {
        puVar17 = puVar22 + -2;
        cVar5 = func_0x000180d295d0(auStackX_10 + -8,puVar17,puVar22);
        if ((cVar5 != '\0') ||
           (cVar5 = func_0x000180d295d0(auStackX_10 + -8,puVar22,puVar17), cVar5 != '\0')) break;
      }
      do {
        puVar15 = puVar15 + 2;
        puVar17 = puVar15;
        puVar20 = puVar22;
        if (puVar16 <= puVar15) goto joined_r0x000180d27b5a;
        cVar5 = func_0x000180d295d0(auStackX_10 + -8,puVar15,puVar22);
        if ((cVar5 != '\0') ||
           (cVar5 = func_0x000180d295d0(auStackX_10 + -8,puVar22,puVar15), cVar5 != '\0'))
        goto joined_r0x000180d27b5a;
      } while( true );
    }
    uVar8 = (longlong)puVar16 - (longlong)puVar12 >> 4;
    if (0 < lVar25) {
      lVar21 = (longlong)(uVar8 - 1) >> 1;
      puVar17 = puVar12 + lVar25 * 2;
      do {
        uVar27 = *(undefined4 *)(puVar17 + -2);
        uVar29 = *(undefined4 *)((longlong)puVar17 + -0xc);
        uStack_38 = puVar17[-2];
        uVar31 = *(undefined4 *)(puVar17 + -1);
        uVar33 = *(undefined4 *)((longlong)puVar17 + -4);
        lVar25 = lVar25 + -1;
        puVar17 = puVar17 + -2;
        lVar24 = lVar25;
        fStack_30 = (float)uVar31;
        uStack_2c = uVar33;
        while (lVar24 < lVar21) {
          lVar13 = lVar24 * 2;
          bVar6 = func_0x000180d295d0(auStackX_10 + -8,puVar12 + (lVar13 + 2) * 2,
                                      puVar12 + (lVar13 + 2) * 2 + -2);
          lVar13 = ((ulonglong)bVar6 ^ 1) + 1 + lVar13;
          puVar15 = puVar12 + lVar13 * 2;
          uVar26 = *(undefined4 *)((longlong)puVar15 + 4);
          uVar28 = *(undefined4 *)(puVar15 + 1);
          uVar30 = *(undefined4 *)((longlong)puVar15 + 0xc);
          puVar22 = puVar12 + lVar24 * 2;
          *(undefined4 *)puVar22 = *(undefined4 *)puVar15;
          *(undefined4 *)((longlong)puVar22 + 4) = uVar26;
          *(undefined4 *)(puVar22 + 1) = uVar28;
          *(undefined4 *)((longlong)puVar22 + 0xc) = uVar30;
          lVar24 = lVar13;
        }
        if ((lVar24 == lVar21) && ((uVar8 & 1) == 0)) {
          puVar15 = puVar12 + uVar8 * 2 + -2;
          uVar26 = *(undefined4 *)((longlong)puVar15 + 4);
          uVar28 = *(undefined4 *)(puVar15 + 1);
          uVar30 = *(undefined4 *)((longlong)puVar15 + 0xc);
          puVar22 = puVar12 + lVar24 * 2;
          *(undefined4 *)puVar22 = *(undefined4 *)puVar15;
          *(undefined4 *)((longlong)puVar22 + 4) = uVar26;
          *(undefined4 *)(puVar22 + 1) = uVar28;
          *(undefined4 *)((longlong)puVar22 + 0xc) = uVar30;
          lVar24 = uVar8 - 1;
        }
        if (lVar25 < lVar24) {
          do {
            lVar13 = lVar24 + -1 >> 1;
            puVar15 = puVar12 + lVar13 * 2;
            cVar5 = func_0x000180d295d0(auStackX_10 + -8,puVar15,&uStack_38);
            if (cVar5 == '\0') break;
            uVar26 = *(undefined4 *)((longlong)puVar15 + 4);
            uVar28 = *(undefined4 *)(puVar15 + 1);
            uVar30 = *(undefined4 *)((longlong)puVar15 + 0xc);
            puVar22 = puVar12 + lVar24 * 2;
            *(undefined4 *)puVar22 = *(undefined4 *)puVar15;
            *(undefined4 *)((longlong)puVar22 + 4) = uVar26;
            *(undefined4 *)(puVar22 + 1) = uVar28;
            *(undefined4 *)((longlong)puVar22 + 0xc) = uVar30;
            lVar24 = lVar13;
          } while (lVar25 < lVar13);
        }
        puVar15 = puVar12 + lVar24 * 2;
        *(undefined4 *)puVar15 = uVar27;
        *(undefined4 *)((longlong)puVar15 + 4) = uVar29;
        *(undefined4 *)(puVar15 + 1) = uVar31;
        *(undefined4 *)((longlong)puVar15 + 0xc) = uVar33;
      } while (0 < lVar25);
    }
    if (1 < (longlong)uVar8) {
      do {
        puVar17 = puVar16 + -2;
        uVar27 = *(undefined4 *)puVar17;
        uVar29 = *(undefined4 *)((longlong)puVar16 + -0xc);
        uStack_38 = *puVar17;
        uVar31 = *(undefined4 *)(puVar16 + -1);
        uVar33 = *(undefined4 *)((longlong)puVar16 + -4);
        lVar25 = 0;
        uVar26 = *(undefined4 *)((longlong)puVar12 + 4);
        uVar28 = *(undefined4 *)(puVar12 + 1);
        uVar30 = *(undefined4 *)((longlong)puVar12 + 0xc);
        uVar8 = (longlong)puVar17 - (longlong)puVar12 >> 4;
        *(undefined4 *)puVar17 = *(undefined4 *)puVar12;
        *(undefined4 *)((longlong)puVar16 + -0xc) = uVar26;
        *(undefined4 *)(puVar16 + -1) = uVar28;
        *(undefined4 *)((longlong)puVar16 + -4) = uVar30;
        lVar21 = uVar8 - 1;
        lVar13 = lVar21 >> 1;
        lVar24 = lVar25;
        fStack_30 = (float)uVar31;
        uStack_2c = uVar33;
        if (0 < lVar13) {
          do {
            lVar25 = lVar24 * 2;
            bVar6 = func_0x000180d295d0(auStackX_10 + -8,puVar12 + (lVar25 + 2) * 2,
                                        puVar12 + (lVar25 + 2) * 2 + -2);
            lVar25 = ((ulonglong)bVar6 ^ 1) + 1 + lVar25;
            puVar16 = puVar12 + lVar25 * 2;
            uVar26 = *(undefined4 *)((longlong)puVar16 + 4);
            uVar28 = *(undefined4 *)(puVar16 + 1);
            uVar30 = *(undefined4 *)((longlong)puVar16 + 0xc);
            puVar15 = puVar12 + lVar24 * 2;
            *(undefined4 *)puVar15 = *(undefined4 *)puVar16;
            *(undefined4 *)((longlong)puVar15 + 4) = uVar26;
            *(undefined4 *)(puVar15 + 1) = uVar28;
            *(undefined4 *)((longlong)puVar15 + 0xc) = uVar30;
            lVar24 = lVar25;
          } while (lVar25 < lVar13);
        }
        if ((lVar25 == lVar13) && ((uVar8 & 1) == 0)) {
          puVar16 = puVar12 + uVar8 * 2 + -2;
          uVar26 = *(undefined4 *)((longlong)puVar16 + 4);
          uVar28 = *(undefined4 *)(puVar16 + 1);
          uVar30 = *(undefined4 *)((longlong)puVar16 + 0xc);
          puVar15 = puVar12 + lVar25 * 2;
          *(undefined4 *)puVar15 = *(undefined4 *)puVar16;
          *(undefined4 *)((longlong)puVar15 + 4) = uVar26;
          *(undefined4 *)(puVar15 + 1) = uVar28;
          *(undefined4 *)((longlong)puVar15 + 0xc) = uVar30;
          lVar25 = lVar21;
        }
        while (0 < lVar25) {
          lVar21 = lVar25 + -1 >> 1;
          puVar16 = puVar12 + lVar21 * 2;
          cVar5 = func_0x000180d295d0(auStackX_10 + -8,puVar16,&uStack_38);
          if (cVar5 == '\0') break;
          uVar26 = *(undefined4 *)((longlong)puVar16 + 4);
          uVar28 = *(undefined4 *)(puVar16 + 1);
          uVar30 = *(undefined4 *)((longlong)puVar16 + 0xc);
          puVar15 = puVar12 + lVar25 * 2;
          *(undefined4 *)puVar15 = *(undefined4 *)puVar16;
          *(undefined4 *)((longlong)puVar15 + 4) = uVar26;
          *(undefined4 *)(puVar15 + 1) = uVar28;
          *(undefined4 *)((longlong)puVar15 + 0xc) = uVar30;
          lVar25 = lVar21;
        }
        puVar16 = puVar12 + lVar25 * 2;
        *(undefined4 *)puVar16 = uVar27;
        *(undefined4 *)((longlong)puVar16 + 4) = uVar29;
        *(undefined4 *)(puVar16 + 1) = uVar31;
        *(undefined4 *)((longlong)puVar16 + 0xc) = uVar33;
        puVar16 = puVar17;
      } while (0x1f < (longlong)((longlong)puVar17 - (longlong)puVar12 & 0xfffffffffffffff0U));
    }
  }
  return;
joined_r0x000180d27b5a:
  puVar23 = puVar22;
  if (puVar17 < puVar16) {
    cVar5 = func_0x000180d295d0(auStackX_10 + -8,puVar20,puVar17);
    if (cVar5 == '\0') {
      cVar5 = func_0x000180d295d0(auStackX_10 + -8,puVar17,puVar20);
      puVar23 = puVar22;
      if (cVar5 != '\0') goto joined_r0x000180d27bab;
      if (puVar15 != puVar17) {
        uVar27 = *(undefined4 *)((longlong)puVar17 + 4);
        uVar29 = *(undefined4 *)(puVar17 + 1);
        uVar31 = *(undefined4 *)((longlong)puVar17 + 0xc);
        uVar10 = *puVar15;
        uVar3 = puVar15[1];
        *(undefined4 *)puVar15 = *(undefined4 *)puVar17;
        *(undefined4 *)((longlong)puVar15 + 4) = uVar27;
        *(undefined4 *)(puVar15 + 1) = uVar29;
        *(undefined4 *)((longlong)puVar15 + 0xc) = uVar31;
        *puVar17 = uVar10;
        puVar17[1] = uVar3;
      }
      puVar15 = puVar15 + 2;
    }
    puVar17 = puVar17 + 2;
    goto joined_r0x000180d27b5a;
  }
joined_r0x000180d27bab:
  for (; puVar12 < puVar23; puVar23 = puVar23 + -2) {
    puVar22 = puVar22 + -2;
    cVar5 = func_0x000180d295d0(auStackX_10 + -8,puVar22,puVar20);
    puVar19 = puVar20;
    if (cVar5 == '\0') {
      cVar5 = func_0x000180d295d0(auStackX_10 + -8,puVar20,puVar22);
      if (cVar5 != '\0') break;
      puVar19 = puVar20 + -2;
      if (puVar19 != puVar22) {
        uVar27 = *(undefined4 *)((longlong)puVar22 + 4);
        uVar29 = *(undefined4 *)(puVar22 + 1);
        uVar31 = *(undefined4 *)((longlong)puVar22 + 0xc);
        uVar10 = *puVar19;
        uVar3 = puVar20[-1];
        *(undefined4 *)puVar19 = *(undefined4 *)puVar22;
        *(undefined4 *)((longlong)puVar20 + -0xc) = uVar27;
        *(undefined4 *)(puVar20 + -1) = uVar29;
        *(undefined4 *)((longlong)puVar20 + -4) = uVar31;
        *puVar22 = uVar10;
        puVar22[1] = uVar3;
      }
    }
    puVar20 = puVar19;
  }
  if (puVar23 != puVar12) {
    puVar22 = puVar23 + -2;
    if (puVar17 == puVar16) {
      puVar19 = puVar20 + -2;
      if (puVar22 != puVar19) {
        uVar10 = puVar20[-1];
        uVar3 = *puVar22;
        uVar4 = puVar23[-1];
        *puVar22 = *puVar19;
        puVar23[-1] = uVar10;
        *puVar19 = uVar3;
        puVar20[-1] = uVar4;
      }
      uVar27 = *(undefined4 *)((longlong)puVar15 + -0xc);
      uVar29 = *(undefined4 *)(puVar15 + -1);
      uVar31 = *(undefined4 *)((longlong)puVar15 + -4);
      uVar10 = *puVar19;
      uVar3 = puVar20[-1];
      *(undefined4 *)puVar19 = *(undefined4 *)(puVar15 + -2);
      *(undefined4 *)((longlong)puVar20 + -0xc) = uVar27;
      *(undefined4 *)(puVar20 + -1) = uVar29;
      *(undefined4 *)((longlong)puVar20 + -4) = uVar31;
      puVar15[-2] = uVar10;
      puVar15[-1] = uVar3;
      puVar15 = puVar15 + -2;
      puVar20 = puVar19;
    }
    else {
      uVar10 = *puVar17;
      uVar3 = puVar17[1];
      uVar27 = *(undefined4 *)((longlong)puVar23 + -0xc);
      uVar29 = *(undefined4 *)(puVar23 + -1);
      uVar31 = *(undefined4 *)((longlong)puVar23 + -4);
      *(undefined4 *)puVar17 = *(undefined4 *)puVar22;
      *(undefined4 *)((longlong)puVar17 + 4) = uVar27;
      *(undefined4 *)(puVar17 + 1) = uVar29;
      *(undefined4 *)((longlong)puVar17 + 0xc) = uVar31;
      *puVar22 = uVar10;
      puVar23[-1] = uVar3;
      puVar17 = puVar17 + 2;
    }
    goto joined_r0x000180d27b5a;
  }
  if (puVar17 != puVar16) {
    if (puVar15 != puVar17) {
      uVar10 = puVar15[1];
      uVar3 = *puVar20;
      uVar4 = puVar20[1];
      *puVar20 = *puVar15;
      puVar20[1] = uVar10;
      *puVar15 = uVar3;
      puVar15[1] = uVar4;
    }
    uVar27 = *(undefined4 *)((longlong)puVar17 + 4);
    uVar29 = *(undefined4 *)(puVar17 + 1);
    uVar31 = *(undefined4 *)((longlong)puVar17 + 0xc);
    uVar10 = *puVar20;
    uVar3 = puVar20[1];
    *(undefined4 *)puVar20 = *(undefined4 *)puVar17;
    *(undefined4 *)((longlong)puVar20 + 4) = uVar27;
    *(undefined4 *)(puVar20 + 1) = uVar29;
    *(undefined4 *)((longlong)puVar20 + 0xc) = uVar31;
    *puVar17 = uVar10;
    puVar17[1] = uVar3;
    puVar15 = puVar15 + 2;
    puVar17 = puVar17 + 2;
    puVar22 = puVar23;
    puVar20 = puVar20 + 2;
    goto joined_r0x000180d27b5a;
  }
  lVar21 = (lVar21 >> 1) + (lVar21 >> 2);
  if ((longlong)((longlong)puVar20 - (longlong)puVar12 & 0xfffffffffffffff0U) <
      (longlong)((longlong)puVar16 - (longlong)puVar15 & 0xfffffffffffffff0U)) {
    FUN_180d27a60(puVar12,puVar20,lVar21,auStackX_10[0]);
    puVar12 = puVar15;
    puVar20 = puVar16;
  }
  else {
    FUN_180d27a60(puVar15,puVar16,lVar21,auStackX_10[0]);
  }
  uVar8 = (longlong)puVar20 - (longlong)puVar12;
  puVar16 = puVar20;
  goto joined_r0x000180d27a95;
}


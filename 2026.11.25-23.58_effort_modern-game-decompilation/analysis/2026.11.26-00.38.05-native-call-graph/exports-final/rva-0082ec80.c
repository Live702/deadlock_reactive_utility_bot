
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_18082ec80(longlong param_1)

{
  float *pfVar1;
  code *pcVar2;
  longlong *plVar3;
  bool bVar4;
  char cVar5;
  int iVar6;
  uint uVar7;
  uint uVar8;
  int iVar9;
  undefined8 uVar10;
  char *pcVar11;
  longlong lVar12;
  longlong *plVar13;
  longlong lVar14;
  ulonglong uVar15;
  uint uVar16;
  int iVar17;
  uint uVar18;
  longlong unaff_GS_OFFSET;
  float fVar19;
  float fVar20;
  float fVar21;
  char acStackX_10 [8];
  uint auStackX_18 [2];
  undefined4 auStackX_20 [2];
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  longlong lStack_a8;
  undefined1 auStack_a0 [16];
  int aiStack_90 [2];
  longlong lStack_88;
  undefined8 uStack_80;
  
  if (*(char *)(_DAT_183c62870 + 0x58) != '\0') {
    return _DAT_183c62870 & 0xffffffffffffff00;
  }
  func_0x0001824d7bc0(_DAT_1842edd00,1);
  if (*(short *)(param_1 + 0x1890) == -1) {
    FUN_180a0e320(acStackX_10,*(undefined4 *)(*(longlong *)(param_1 + 0x10) + 0x38));
    fVar19 = (float)func_0x000180252070(acStackX_10,param_1 + 0x1880);
    if ((*(float *)(*(longlong *)(param_1 + 800) + 0xcb4) <= fVar19) &&
       ((lVar14 = *(longlong *)(param_1 + 0x1868) + 0x10e0, lVar14 == 0 ||
        ((cVar5 = func_0x0001805576e0(lVar14), cVar5 == '\0' &&
         (lVar14 = func_0x000180545bf0(lVar14), lVar14 == 0)))))) {
      lVar14 = *(longlong *)(param_1 + 0x1868) + 0x10e0;
      lStack_a8 = lVar14;
      if ((lVar14 != 0) && ((*(byte *)(_DAT_183823e00 + 0x44) & 1) == 0)) {
        uVar10 = func_0x000180252080(auStackX_20,param_1 + 0x1880,
                                     *(undefined4 *)
                                      (*(longlong *)(*(longlong *)(param_1 + 0x1870) + 0x4b98) +
                                      0x6c));
        FUN_180a0e320(auStackX_18,*(undefined4 *)(*(longlong *)(param_1 + 0x10) + 0x38));
        pcVar11 = (char *)func_0x0001802539c0(uVar10,acStackX_10,auStackX_18);
        if (*pcVar11 < '\x01') {
          lVar12 = func_0x0001805efdd0(param_1);
          if (lVar12 == 0) {
LAB_18082eded:
            bVar4 = false;
          }
          else {
            plVar13 = (longlong *)func_0x0001805efdd0(param_1);
            cVar5 = (**(code **)(*plVar13 + 0x530))(plVar13);
            if (cVar5 == '\0') goto LAB_18082eded;
            bVar4 = true;
          }
          lVar12 = func_0x0001805efdd0(param_1);
          if (lVar12 == 0) {
LAB_18082ee18:
            acStackX_10[0] = '\0';
          }
          else {
            plVar13 = (longlong *)func_0x0001805efdd0(param_1);
            cVar5 = (**(code **)(*plVar13 + 0x538))(plVar13);
            acStackX_10[0] = '\x01';
            if (cVar5 == '\0') goto LAB_18082ee18;
          }
          if (bVar4) {
            (**(code **)(**(longlong **)(param_1 + 0x1868) + 0x5c8))
                      (*(longlong **)(param_1 + 0x1868),auStack_a0);
            uVar10 = func_0x0001805efdd0(param_1);
            cVar5 = FUN_180c39800(auStack_a0,uVar10,4);
            fVar19 = _DAT_1829d73c4;
            if (cVar5 != '\0') {
              lVar12 = 0;
              iVar9 = 0;
              iVar17 = 0;
              uVar16 = 0;
              lStack_88 = 0;
              uStack_80 = 0;
              aiStack_90[0] = 0;
              auStackX_18[0] = 0;
              do {
                uVar18 = auStackX_18[0];
                plVar13 = (longlong *)FUN_180542580(lVar14,auStackX_18[0] & 0xffff);
                if (((((plVar13 != (longlong *)0x0) &&
                      (cVar5 = (**(code **)(*(longlong *)plVar13[100] + 0x68))
                                         ((longlong *)plVar13[100],0x24), cVar5 == '\0')) &&
                     (iVar6 = (**(code **)(*plVar13 + 0x958))(plVar13), iVar6 != 1)) &&
                    ((cVar5 = FUN_180a275c0(_DAT_184320808), cVar5 == '\0' ||
                     (cVar5 = (**(code **)(*(longlong *)plVar13[100] + 0x68))
                                        ((longlong *)plVar13[100],0x2a), cVar5 == '\0')))) &&
                   ((cVar5 = FUN_180557bb0(plVar13), cVar5 != '\0' &&
                    ((uVar18 != 3 || (acStackX_10[0] != '\0')))))) {
                  uVar7 = (**(code **)(*plVar13 + 0x948))(plVar13);
                  uVar8 = (**(code **)(*plVar13 + 0xa18))(plVar13);
                  uVar10 = func_0x0001805efdd0(param_1);
                  fVar20 = (float)FUN_180c474f0(auStack_a0,uVar10,0);
                  fVar21 = 0.0;
                  if ((uVar8 != 0x100) || (acStackX_10[0] != '\0')) {
                    if ((uVar8 & 0x3f) == 0) {
                      auStackX_20[0] = 8;
                      cVar5 = (**(code **)(*plVar13 + 0x980))(plVar13,auStackX_20);
                      if (cVar5 == '\0') {
                        if ((uVar7 < 4) || (uVar7 == 5)) {
                          fVar21 = (float)(**(code **)(*plVar13 + 0x808))(plVar13);
                          if (fVar21 <= 0.0) {
                            fVar21 = *(float *)(*(longlong *)
                                                 (*(longlong *)(param_1 + 0x1870) + 0x4b98) + 0xb4);
                          }
                          else {
                            fVar21 = (float)(**(code **)(*plVar13 + 0x808))(plVar13);
                          }
                        }
                      }
                      else {
                        fVar21 = (float)(**(code **)(*plVar13 + 0x808))(plVar13);
                        if (fVar21 <= 0.0) {
                          lVar14 = plVar13[100];
                          lVar12 = *(longlong *)
                                    (*(longlong *)(unaff_GS_OFFSET + 0x58) +
                                    (ulonglong)__tls_index * 8);
                          if ((*(int *)(lVar12 + 0x4b48) < _DAT_1839cbf80) &&
                             (FUN_1828cd2bc(&DAT_1839cbf80), _DAT_1839cbf80 == -1)) {
                            _DAT_1839cbf78 = _MakeGlobalSymbol(&UNK_1829ca250);
                            FUN_1828cd250(&DAT_1839cbf80);
                          }
                          uStack_c8 = _DAT_1839cbf78;
                          cVar5 = FUN_18054e1a0(lVar14,&uStack_c8);
                          if (cVar5 == '\0') {
                            lVar14 = plVar13[100];
                            if ((*(int *)(lVar12 + 0x4b48) < _DAT_1839cbf80) &&
                               (FUN_1828cd2bc(&DAT_1839cbf80), _DAT_1839cbf80 == -1)) {
                              _DAT_1839cbf78 = _MakeGlobalSymbol(&UNK_1829ca250);
                              FUN_1828cd250(&DAT_1839cbf80);
                            }
                            uStack_b8 = _DAT_1839cbf78;
                            cVar5 = FUN_18054e260(lVar14,&uStack_b8);
                            if (cVar5 == '\0') {
                              fVar21 = *(float *)(*(longlong *)
                                                   (*(longlong *)(param_1 + 0x1870) + 0x4b98) + 0xb4
                                                 );
                              iVar17 = (int)uStack_80;
                              uVar16 = uStack_80._4_4_;
                              uVar18 = auStackX_18[0];
                            }
                            else {
                              pcVar2 = *(code **)plVar13[0x99];
                              if ((*(int *)(lVar12 + 0x4b48) < _DAT_1839cbf80) &&
                                 (FUN_1828cd2bc(&DAT_1839cbf80), _DAT_1839cbf80 == -1)) {
                                _DAT_1839cbf78 = _MakeGlobalSymbol(&UNK_1829ca250);
                                FUN_1828cd250(&DAT_1839cbf80);
                              }
                              uStack_b0 = _DAT_1839cbf78;
                              lVar14 = (*pcVar2)(plVar13 + 0x99,&uStack_b0);
                              fVar21 = *(float *)(*(longlong *)
                                                   (*(longlong *)(param_1 + 0x1870) + 0x4b98) + 0xb0
                                                 ) * *(float *)(lVar14 + 0xd8);
                              iVar17 = (int)uStack_80;
                              uVar16 = uStack_80._4_4_;
                              uVar18 = auStackX_18[0];
                            }
                          }
                          else {
                            pcVar2 = *(code **)(plVar13[0x9a] + 0x60);
                            if ((*(int *)(lVar12 + 0x4b48) < _DAT_1839cbf80) &&
                               (FUN_1828cd2bc(&DAT_1839cbf80), _DAT_1839cbf80 == -1)) {
                              _DAT_1839cbf78 = _MakeGlobalSymbol(&UNK_1829ca250);
                              FUN_1828cd250(&DAT_1839cbf80);
                            }
                            uStack_c0 = _DAT_1839cbf78;
                            lVar14 = *(longlong *)(*(longlong *)(param_1 + 0x1870) + 0x4b98);
                            fVar21 = (float)(*pcVar2)(plVar13 + 0x9a,&uStack_c0);
                            fVar21 = fVar21 * *(float *)(lVar14 + 0xb0);
                            iVar17 = (int)uStack_80;
                            uVar16 = uStack_80._4_4_;
                            uVar18 = auStackX_18[0];
                          }
                        }
                        else {
                          fVar21 = (float)(**(code **)(*plVar13 + 0x808))(plVar13);
                        }
                      }
                    }
                    else {
                      plVar3 = *(longlong **)(param_1 + 0x1868);
                      iVar9 = func_0x000181d544d0(plVar3);
                      iVar6 = (**(code **)(*plVar3 + 0x5a8))(plVar3);
                      lVar14 = *(longlong *)(*(longlong *)(param_1 + 0x1870) + 0x4b98);
                      fVar21 = ((float)iVar9 * fVar19) / (float)iVar6;
                      pfVar1 = (float *)(lVar14 + 0xbc);
                      if (*pfVar1 <= fVar21 && fVar21 != *pfVar1) goto LAB_18082f3c4;
                      fVar21 = *(float *)(lVar14 + 0xb8);
                    }
                    if ((fVar20 < fVar21 * *(float *)(*(longlong *)
                                                       (*(longlong *)(param_1 + 0x1870) + 0x4b98) +
                                                     0xc4)) ||
                       (iVar9 = (**(code **)(*plVar13 + 0x948))(plVar13), iVar9 == 9)) {
                      lVar14 = (longlong)aiStack_90[0];
                      iVar6 = iVar17;
                      if ((aiStack_90[0] == iVar17) && ((uVar16 >> 0x1e & 1) == 0)) {
                        if (0x7ffffffe < iVar17) {
                          UtlVectorMemory_FailedAllocation(iVar17,1);
                        }
                        uVar18 = iVar17 + 1;
                        iVar6 = UtlVectorMemory_CalcNewAllocationCount
                                          (iVar17,uVar16 & 0x3fffffff,uVar18,8);
                        if (iVar6 < (int)uVar18) {
                          if ((iVar6 == 0) && (0x7fffffff < uVar18)) {
                            iVar6 = -1;
                          }
                          else {
                            do {
                              iVar6 = (int)(iVar6 + uVar18) / 2;
                            } while (iVar6 < (int)uVar18);
                          }
                        }
                        lStack_88 = UtlVectorMemory_Alloc
                                              (lStack_88,(uVar16 & 0xc0000000) == 0,
                                               (longlong)iVar6 << 3,(longlong)iVar17 << 3);
                        if ((uVar16 & 0xc0000000) != 0) {
                          uVar16 = uVar16 & 0x3fffffff;
                          uStack_80 = (ulonglong)uVar16 << 0x20;
                        }
                        uStack_80 = CONCAT44(uStack_80._4_4_,iVar6);
                      }
                      aiStack_90[0] = aiStack_90[0] + 1;
                      *(longlong **)(lStack_88 + lVar14 * 8) = plVar13;
                      lVar12 = lStack_88;
                      iVar9 = aiStack_90[0];
                      iVar17 = iVar6;
                      uVar18 = auStackX_18[0];
                      goto LAB_18082f3cb;
                    }
                  }
LAB_18082f3c4:
                  lVar12 = lStack_88;
                  iVar9 = aiStack_90[0];
                }
LAB_18082f3cb:
                auStackX_18[0] = uVar18 + 1;
                lVar14 = lStack_a8;
              } while ((int)auStackX_18[0] < 8);
              if (iVar9 < 1) {
                uVar15 = 0;
                FUN_1807d5270(aiStack_90);
              }
              else {
                iVar9 = RandomInt(0,iVar9 + -1);
                uVar15 = 1;
                *(undefined2 *)(param_1 + 0x1890) =
                     *(undefined2 *)(*(longlong *)(lVar12 + (longlong)iVar9 * 8) + 0x644);
                *(undefined1 *)(param_1 + 0x1898) = 1;
                FUN_1807d5270(aiStack_90);
              }
              goto LAB_18082f45f;
            }
          }
        }
      }
      uVar15 = 0;
      goto LAB_18082f45f;
    }
  }
  uVar15 = 1;
LAB_18082f45f:
  func_0x0001824d7bc0(_DAT_1842edd00,0);
  return uVar15;
}


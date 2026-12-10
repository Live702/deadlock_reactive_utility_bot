
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_180c39670(undefined8 param_1,undefined8 param_2,longlong param_3,ulonglong param_4)

{
  short sVar1;
  short sVar2;
  undefined8 uVar3;
  undefined *puStack_158;
  undefined8 uStack_150;
  ulonglong uStack_148;
  undefined8 uStack_140;
  undefined8 uStack_138;
  undefined8 uStack_130;
  undefined4 uStack_128;
  undefined4 uStack_124;
  undefined1 uStack_120;
  byte bStack_11f;
  undefined1 uStack_118;
  undefined1 auStack_108 [8];
  longlong lStack_100;
  undefined1 auStack_d8 [32];
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined4 uStack_a0;
  undefined4 uStack_9c;
  undefined4 uStack_98;
  undefined4 uStack_94;
  float fStack_5c;
  undefined8 uStack_58;
  undefined1 aauStack_48 [2] [16];
  undefined1 uStack_20;
  
  func_0x00018024f370(auStack_d8);
  uStack_94 = 0x7000000;
  uStack_b8 = 0;
  uStack_b0 = 0;
  uStack_a8 = 0;
  uStack_a0 = 0;
  uStack_98 = 0;
  uStack_9c = 0xffffffff;
  uStack_58 = 0xffffffffffffffff;
  FUN_18260beb0(auStack_108);
  bStack_11f = bStack_11f & 0xc9 | 0x49;
  puStack_158 = &UNK_1829c9480;
  uStack_138 = 0xffffffffffffffff;
  uStack_150 = 0x10000000c3041;
  uStack_148 = (param_4 & 0xff) << 0x30 | 0xc0000;
  uStack_130 = 0xffffffffffffffff;
  uStack_128 = 0;
  uStack_124 = 0xf00ffff;
  aauStack_48[0]._8_4_ = _DAT_1829c8cb8;
  aauStack_48[0]._0_8_ = _DAT_1829c8cb0;
  aauStack_48[0]._12_4_ = 0;
  uStack_120 = 3;
  uStack_118 = 0;
  uStack_140 = 0x40;
  uStack_20 = 0;
  FUN_181c86430(_DAT_183810010,aauStack_48,param_1,param_2,&puStack_158,auStack_108);
  if ((lStack_100 == param_3) || (fStack_5c == _DAT_1829d7354)) {
LAB_180c397d3:
    uVar3 = 1;
  }
  else {
    if ((param_3 != 0) && (lStack_100 != 0)) {
      sVar1 = FUN_181c5e4d0();
      sVar2 = FUN_181c5e4d0(param_3);
      if (sVar1 == sVar2) goto LAB_180c397d3;
    }
    uVar3 = 0;
  }
  return uVar3;
}


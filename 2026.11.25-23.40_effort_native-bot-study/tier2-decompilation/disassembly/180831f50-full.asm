
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180831f50 <.text+0x830f50>:
   180831f50:	40 55                	rex push rbp
   180831f52:	53                   	push   rbx
   180831f53:	41 56                	push   r14
   180831f55:	41 57                	push   r15
   180831f57:	48 8d 6c 24 98       	lea    rbp,[rsp-0x68]
   180831f5c:	48 81 ec 68 01 00 00 	sub    rsp,0x168
   180831f63:	48 8d 05 46 1c 32 02 	lea    rax,[rip+0x2321c46]        # 0x182b53bb0
   180831f6a:	48 c7 44 24 58 ac 03 	mov    QWORD PTR [rsp+0x58],0x3ac
   180831f71:	00 00 
   180831f73:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   180831f78:	4c 8d 45 30          	lea    r8,[rbp+0x30]
   180831f7c:	0f 10 44 24 50       	movups xmm0,XMMWORD PTR [rsp+0x50]
   180831f81:	48 8d 05 18 1c 32 02 	lea    rax,[rip+0x2321c18]        # 0x182b53ba0
   180831f88:	4c 8b f1             	mov    r14,rcx
   180831f8b:	48 89 44 24 60       	mov    QWORD PTR [rsp+0x60],rax
   180831f90:	48 8d 15 71 15 ed 02 	lea    rdx,[rip+0x2ed1571]        # 0x183703508
   180831f97:	f2 0f 10 4c 24 60    	movsd  xmm1,QWORD PTR [rsp+0x60]
   180831f9d:	48 8d 0d 64 1c 32 02 	lea    rcx,[rip+0x2321c64]        # 0x182b53c08
   180831fa4:	f2 0f 11 4d 40       	movsd  QWORD PTR [rbp+0x40],xmm1
   180831fa9:	45 33 ff             	xor    r15d,r15d
   180831fac:	0f 29 45 30          	movaps XMMWORD PTR [rbp+0x30],xmm0
   180831fb0:	ff 15 5a 12 17 02    	call   QWORD PTR [rip+0x217125a]        # 0x1829a3210
   180831fb6:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   180831fba:	48 8b d8             	mov    rbx,rax
   180831fbd:	e8 8e d3 5e 00       	call   0x180e1f350
   180831fc2:	48 85 c0             	test   rax,rax
   180831fc5:	0f 84 47 07 00 00    	je     0x180832712
   180831fcb:	49 8b 46 18          	mov    rax,QWORD PTR [r14+0x18]
   180831fcf:	8b 88 38 0d 00 00    	mov    ecx,DWORD PTR [rax+0xd38]
   180831fd5:	83 f9 ff             	cmp    ecx,0xffffffff
   180831fd8:	0f 84 34 07 00 00    	je     0x180832712
   180831fde:	4c 8b 05 6b 9f 19 03 	mov    r8,QWORD PTR [rip+0x3199f6b]        # 0x1839cbf50
   180831fe5:	4d 85 c0             	test   r8,r8
   180831fe8:	0f 84 24 07 00 00    	je     0x180832712
   180831fee:	83 f9 fe             	cmp    ecx,0xfffffffe
   180831ff1:	74 2e                	je     0x180832021
   180831ff3:	8b c1                	mov    eax,ecx
   180831ff5:	25 ff 7f 00 00       	and    eax,0x7fff
   180831ffa:	8b d0                	mov    edx,eax
   180831ffc:	48 c1 e8 09          	shr    rax,0x9
   180832000:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180832004:	4d 85 c9             	test   r9,r9
   180832007:	74 18                	je     0x180832021
   180832009:	81 e2 ff 01 00 00    	and    edx,0x1ff
   18083200f:	48 6b c2 70          	imul   rax,rdx,0x70
   180832013:	49 03 c1             	add    rax,r9
   180832016:	74 09                	je     0x180832021
   180832018:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   18083201b:	49 0f 45 c7          	cmovne rax,r15
   18083201f:	eb 03                	jmp    0x180832024
   180832021:	49 8b c7             	mov    rax,r15
   180832024:	48 85 c0             	test   rax,rax
   180832027:	0f 84 e5 06 00 00    	je     0x180832712
   18083202d:	4c 39 38             	cmp    QWORD PTR [rax],r15
   180832030:	0f 84 dc 06 00 00    	je     0x180832712
   180832036:	48 8b 05 7b 06 43 03 	mov    rax,QWORD PTR [rip+0x343067b]        # 0x183c626b8

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018083203d <.text+0x83103d>:
   18083203d:	4c 89 a4 24 a8 01 00 	mov    QWORD PTR [rsp+0x1a8],r12
   180832044:	00 
   180832045:	41 bc ff 00 00 00    	mov    r12d,0xff
   18083204b:	4c 89 ac 24 60 01 00 	mov    QWORD PTR [rsp+0x160],r13
   180832052:	00 
   180832053:	0f 29 b4 24 50 01 00 	movaps XMMWORD PTR [rsp+0x150],xmm6
   18083205a:	00 
   18083205b:	48 89 b4 24 98 01 00 	mov    QWORD PTR [rsp+0x198],rsi
   180832062:	00 
   180832063:	48 89 bc 24 a0 01 00 	mov    QWORD PTR [rsp+0x1a0],rdi
   18083206a:	00 
   18083206b:	44 38 78 58          	cmp    BYTE PTR [rax+0x58],r15b
   18083206f:	0f 84 85 01 00 00    	je     0x1808321fa
   180832075:	49 8b 8e 90 4b 00 00 	mov    rcx,QWORD PTR [r14+0x4b90]
   18083207c:	e8 4f dd db ff       	call   0x1805efdd0
   180832081:	48 85 c0             	test   rax,rax
   180832084:	74 37                	je     0x1808320bd
   180832086:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
   18083208a:	48 85 c0             	test   rax,rax
   18083208d:	74 2e                	je     0x1808320bd
   18083208f:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
   180832092:	b9 ff 7f 00 00       	mov    ecx,0x7fff
   180832097:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
   18083209a:	44 8b c2             	mov    r8d,edx
   18083209d:	83 e0 01             	and    eax,0x1
   1808320a0:	41 c1 e8 0f          	shr    r8d,0xf
   1808320a4:	44 2b c0             	sub    r8d,eax
   1808320a7:	8b c2                	mov    eax,edx
   1808320a9:	25 ff 7f 00 00       	and    eax,0x7fff
   1808320ae:	41 c1 e0 0f          	shl    r8d,0xf
   1808320b2:	83 fa ff             	cmp    edx,0xffffffff
   1808320b5:	0f 45 c8             	cmovne ecx,eax
   1808320b8:	44 0b c1             	or     r8d,ecx
   1808320bb:	eb 06                	jmp    0x1808320c3
   1808320bd:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
   1808320c3:	48 8d 8d 90 00 00 00 	lea    rcx,[rbp+0x90]
   1808320ca:	44 89 85 90 00 00 00 	mov    DWORD PTR [rbp+0x90],r8d
   1808320d1:	e8 ca 96 b7 ff       	call   0x1803ab7a0
   1808320d6:	84 c0                	test   al,al
   1808320d8:	0f 84 1c 01 00 00    	je     0x1808321fa
   1808320de:	48 8d 95 90 00 00 00 	lea    rdx,[rbp+0x90]
   1808320e5:	49 8b ce             	mov    rcx,r14
   1808320e8:	e8 33 c7 fc ff       	call   0x1807fe820
   1808320ed:	48 8b c8             	mov    rcx,rax
   1808320f0:	e8 0b 97 b7 ff       	call   0x1803ab800
   1808320f5:	48 8b c8             	mov    rcx,rax
   1808320f8:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1808320fb:	ff 92 38 05 00 00    	call   QWORD PTR [rdx+0x538]
   180832101:	49 8b ce             	mov    rcx,r14
   180832104:	0f b6 f0             	movzx  esi,al
   180832107:	e8 74 e9 fc ff       	call   0x180800a80
   18083210c:	48 8d 95 90 00 00 00 	lea    rdx,[rbp+0x90]
   180832113:	49 8b ce             	mov    rcx,r14
   180832116:	0f 28 f0             	movaps xmm6,xmm0
   180832119:	e8 02 c7 fc ff       	call   0x1807fe820
   18083211e:	48 8b c8             	mov    rcx,rax
   180832121:	e8 da 96 b7 ff       	call   0x1803ab800
   180832126:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   18083212b:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18083212e:	4c 8b 81 c8 05 00 00 	mov    r8,QWORD PTR [rcx+0x5c8]
   180832135:	48 8b c8             	mov    rcx,rax
   180832138:	41 ff d0             	call   r8
   18083213b:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   18083213f:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   180832144:	48 8b f8             	mov    rdi,rax
   180832147:	4c 8b 01             	mov    r8,QWORD PTR [rcx]
   18083214a:	41 ff 90 c8 05 00 00 	call   QWORD PTR [r8+0x5c8]
   180832151:	f3 0f 11 74 24 38    	movss  DWORD PTR [rsp+0x38],xmm6
   180832157:	40 84 f6             	test   sil,sil
   18083215a:	41 8b d4             	mov    edx,r12d
   18083215d:	c6 44 24 30 01       	mov    BYTE PTR [rsp+0x30],0x1
   180832162:	b8 64 00 00 00       	mov    eax,0x64
   180832167:	41 8b cf             	mov    ecx,r15d
   18083216a:	0f 44 d0             	cmove  edx,eax
   18083216d:	41 0f 44 cc          	cmove  ecx,r12d
   180832171:	89 54 24 28          	mov    DWORD PTR [rsp+0x28],edx
   180832175:	45 8b cf             	mov    r9d,r15d
   180832178:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
   18083217c:	45 0f 44 cc          	cmove  r9d,r12d
   180832180:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   180832185:	45 8b c4             	mov    r8d,r12d
   180832188:	48 8b d7             	mov    rdx,rdi
   18083218b:	e8 30 aa 57 01       	call   0x181dacbc0
   180832190:	49 8b ce             	mov    rcx,r14
   180832193:	e8 e8 e8 fc ff       	call   0x180800a80
   180832198:	48 8d 95 90 00 00 00 	lea    rdx,[rbp+0x90]
   18083219f:	49 8b ce             	mov    rcx,r14
   1808321a2:	0f 28 f0             	movaps xmm6,xmm0
   1808321a5:	e8 76 c6 fc ff       	call   0x1807fe820
   1808321aa:	48 8b c8             	mov    rcx,rax
   1808321ad:	e8 4e 96 b7 ff       	call   0x1803ab800
   1808321b2:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   1808321b7:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1808321ba:	4c 8b 81 c8 05 00 00 	mov    r8,QWORD PTR [rcx+0x5c8]
   1808321c1:	48 8b c8             	mov    rcx,rax
   1808321c4:	41 ff d0             	call   r8
   1808321c7:	f3 0f 10 0d 41 7f 32 	movss  xmm1,DWORD PTR [rip+0x2327f41]        # 0x182b5a110
   1808321ce:	02 
   1808321cf:	40 84 f6             	test   sil,sil
   1808321d2:	f3 0f 11 74 24 30    	movss  DWORD PTR [rsp+0x30],xmm6
   1808321d8:	41 8b cf             	mov    ecx,r15d
   1808321db:	41 0f 44 cc          	cmove  ecx,r12d
   1808321df:	c6 44 24 28 01       	mov    BYTE PTR [rsp+0x28],0x1
   1808321e4:	45 8b cf             	mov    r9d,r15d
   1808321e7:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
   1808321eb:	48 8b c8             	mov    rcx,rax
   1808321ee:	45 0f 44 cc          	cmove  r9d,r12d
   1808321f2:	45 8b c4             	mov    r8d,r12d
   1808321f5:	e8 b6 8f 58 01       	call   0x181dbb1b0
   1808321fa:	41 83 ae e0 4b 00 00 	sub    DWORD PTR [r14+0x4be0],0x1
   180832201:	01 
   180832202:	79 32                	jns    0x180832236
   180832204:	49 8b ce             	mov    rcx,r14
   180832207:	e8 94 f8 fa ff       	call   0x1807e1aa0
   18083220c:	49 8b ce             	mov    rcx,r14
   18083220f:	41 88 86 a0 4a 00 00 	mov    BYTE PTR [r14+0x4aa0],al
   180832216:	e8 65 f6 fa ff       	call   0x1807e1880
   18083221b:	41 88 86 a1 4a 00 00 	mov    BYTE PTR [r14+0x4aa1],al
   180832222:	49 8b 86 98 4b 00 00 	mov    rax,QWORD PTR [r14+0x4b98]
   180832229:	8b 88 0c 01 00 00    	mov    ecx,DWORD PTR [rax+0x10c]
   18083222f:	41 89 8e e0 4b 00 00 	mov    DWORD PTR [r14+0x4be0],ecx
   180832236:	4c 8d 2d 73 66 31 02 	lea    r13,[rip+0x2316673]        # 0x182b488b0
   18083223d:	44 89 7d 88          	mov    DWORD PTR [rbp-0x78],r15d
   180832241:	45 33 c0             	xor    r8d,r8d
   180832244:	4c 89 6d 80          	mov    QWORD PTR [rbp-0x80],r13
   180832248:	33 d2                	xor    edx,edx
   18083224a:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
   18083224e:	e8 1d e5 47 00       	call   0x180cb0770
   180832253:	48 8d 05 9e 66 31 02 	lea    rax,[rip+0x231669e]        # 0x182b488f8
   18083225a:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
   18083225e:	48 8d 4d f0          	lea    rcx,[rbp-0x10]
   180832262:	48 8d 05 d7 66 31 02 	lea    rax,[rip+0x23166d7]        # 0x182b48940
   180832269:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
   18083226d:	e8 2e e7 8b 00       	call   0x1810f09a0
   180832272:	48 8d 05 57 67 31 02 	lea    rax,[rip+0x2316757]        # 0x182b489d0
   180832279:	44 89 7d 10          	mov    DWORD PTR [rbp+0x10],r15d
   18083227d:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
   180832281:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   180832285:	48 8d 05 8c 67 31 02 	lea    rax,[rip+0x231678c]        # 0x182b48a18
   18083228c:	4c 89 7d 18          	mov    QWORD PTR [rbp+0x18],r15
   180832290:	49 8b ce             	mov    rcx,r14
   180832293:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
   180832297:	4c 89 7d 20          	mov    QWORD PTR [rbp+0x20],r15
   18083229b:	e8 70 21 fe ff       	call   0x180814410
   1808322a0:	48 8b 05 f9 04 43 03 	mov    rax,QWORD PTR [rip+0x34304f9]        # 0x183c627a0
   1808322a7:	0f 57 f6             	xorps  xmm6,xmm6
   1808322aa:	44 38 78 58          	cmp    BYTE PTR [rax+0x58],r15b
   1808322ae:	0f 84 a6 00 00 00    	je     0x18083235a
   1808322b4:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   1808322b8:	48 8d 54 24 74       	lea    rdx,[rsp+0x74]
   1808322bd:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1808322c0:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1808322c6:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   1808322ca:	48 8d 54 24 68       	lea    rdx,[rsp+0x68]
   1808322cf:	e8 2c 4a a3 ff       	call   0x180266d00
   1808322d4:	f3 0f 10 15 e8 50 1a 	movss  xmm2,DWORD PTR [rip+0x21a50e8]        # 0x1829d73c4
   1808322db:	02 
   1808322dc:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   1808322e1:	f3 0f 10 44 24 68    	movss  xmm0,DWORD PTR [rsp+0x68]
   1808322e7:	f3 0f 10 4c 24 70    	movss  xmm1,DWORD PTR [rsp+0x70]
   1808322ed:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   1808322f1:	f3 0f 59 c2          	mulss  xmm0,xmm2
   1808322f5:	f3 0f 59 ca          	mulss  xmm1,xmm2
   1808322f9:	f3 0f 58 44 24 74    	addss  xmm0,DWORD PTR [rsp+0x74]
   1808322ff:	f3 0f 58 4c 24 7c    	addss  xmm1,DWORD PTR [rsp+0x7c]
   180832305:	f3 0f 11 44 24 40    	movss  DWORD PTR [rsp+0x40],xmm0
   18083230b:	f3 0f 10 44 24 6c    	movss  xmm0,DWORD PTR [rsp+0x6c]
   180832311:	f3 0f 59 c2          	mulss  xmm0,xmm2
   180832315:	f3 0f 11 4c 24 48    	movss  DWORD PTR [rsp+0x48],xmm1
   18083231b:	f3 0f 58 44 24 78    	addss  xmm0,DWORD PTR [rsp+0x78]
   180832321:	f3 0f 11 44 24 44    	movss  DWORD PTR [rsp+0x44],xmm0
   180832327:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18083232a:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   180832330:	f3 0f 11 74 24 38    	movss  DWORD PTR [rsp+0x38],xmm6
   180832336:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   18083233b:	c6 44 24 30 01       	mov    BYTE PTR [rsp+0x30],0x1
   180832340:	48 8d 4c 24 50       	lea    rcx,[rsp+0x50]
   180832345:	44 89 64 24 28       	mov    DWORD PTR [rsp+0x28],r12d
   18083234a:	45 33 c9             	xor    r9d,r9d
   18083234d:	45 8b c4             	mov    r8d,r12d
   180832350:	44 89 7c 24 20       	mov    DWORD PTR [rsp+0x20],r15d
   180832355:	e8 66 a8 57 01       	call   0x181dacbc0
   18083235a:	49 8b ce             	mov    rcx,r14
   18083235d:	e8 4e 7f fe ff       	call   0x18081a2b0
   180832362:	4c 8b a4 24 a8 01 00 	mov    r12,QWORD PTR [rsp+0x1a8]
   180832369:	00 
   18083236a:	84 c0                	test   al,al
   18083236c:	0f 84 5b 03 00 00    	je     0x1808326cd

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180832372 <.text+0x831372>:
   180832372:	45 39 be b0 4b 00 00 	cmp    DWORD PTR [r14+0x4bb0],r15d
   180832379:	7e 0e                	jle    0x180832389
   18083237b:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   18083237f:	49 8b ce             	mov    rcx,r14
   180832382:	e8 d9 9a fc ff       	call   0x1807fbe60
   180832387:	eb 5e                	jmp    0x1808323e7
   180832389:	f3 0f 10 05 67 50 1a 	movss  xmm0,DWORD PTR [rip+0x21a5067]        # 0x1829d73f8
   180832390:	02 
   180832391:	41 0f 2e 86 d0 4b 00 	ucomiss xmm0,DWORD PTR [r14+0x4bd0]
   180832398:	00 
   180832399:	7a 40                	jp     0x1808323db
   18083239b:	75 3e                	jne    0x1808323db
   18083239d:	41 0f 2e 86 d4 4b 00 	ucomiss xmm0,DWORD PTR [r14+0x4bd4]
   1808323a4:	00 
   1808323a5:	7a 34                	jp     0x1808323db
   1808323a7:	75 32                	jne    0x1808323db
   1808323a9:	41 0f 2e 86 d8 4b 00 	ucomiss xmm0,DWORD PTR [r14+0x4bd8]
   1808323b0:	00 
   1808323b1:	7a 28                	jp     0x1808323db
   1808323b3:	75 26                	jne    0x1808323db
   1808323b5:	49 8b ce             	mov    rcx,r14
   1808323b8:	e8 d3 80 fe ff       	call   0x18081a490
   1808323bd:	84 c0                	test   al,al
   1808323bf:	75 0c                	jne    0x1808323cd
   1808323c1:	49 8b ce             	mov    rcx,r14
   1808323c4:	e8 c7 82 fe ff       	call   0x18081a690
   1808323c9:	84 c0                	test   al,al
   1808323cb:	74 1a                	je     0x1808323e7
   1808323cd:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   1808323d1:	49 8b ce             	mov    rcx,r14
   1808323d4:	e8 47 13 00 00       	call   0x180833720
   1808323d9:	eb 0c                	jmp    0x1808323e7
   1808323db:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   1808323df:	49 8b ce             	mov    rcx,r14
   1808323e2:	e8 89 d9 fe ff       	call   0x18081fd70
   1808323e7:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   1808323eb:	49 8b ce             	mov    rcx,r14
   1808323ee:	e8 2d 92 fc ff       	call   0x1807fb620
   1808323f3:	48 8b 05 fe 01 43 03 	mov    rax,QWORD PTR [rip+0x34301fe]        # 0x183c625f8
   1808323fa:	8b 78 58             	mov    edi,DWORD PTR [rax+0x58]
   1808323fd:	85 ff                	test   edi,edi
   1808323ff:	78 21                	js     0x180832422
   180832401:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   180832405:	48 8d 95 90 00 00 00 	lea    rdx,[rbp+0x90]
   18083240c:	e8 6f a1 ca 01       	call   0x1824dc580
   180832411:	3b bd 90 00 00 00    	cmp    edi,DWORD PTR [rbp+0x90]
   180832417:	74 09                	je     0x180832422
   180832419:	49 8d b6 a8 4a 00 00 	lea    rsi,[r14+0x4aa8]
   180832420:	eb 13                	jmp    0x180832435
   180832422:	49 8d b6 a8 4a 00 00 	lea    rsi,[r14+0x4aa8]
   180832429:	48 8b ce             	mov    rcx,rsi
   18083242c:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   180832430:	e8 4b a6 fa ff       	call   0x1807dca80
   180832435:	49 63 86 c0 4a 00 00 	movsxd rax,DWORD PTR [r14+0x4ac0]
   18083243c:	83 f8 ff             	cmp    eax,0xffffffff
   18083243f:	0f 84 9f 00 00 00    	je     0x1808324e4
   180832445:	3b 06                	cmp    eax,DWORD PTR [rsi]
   180832447:	0f 8d 97 00 00 00    	jge    0x1808324e4
   18083244d:	48 69 f8 a8 00 00 00 	imul   rdi,rax,0xa8
   180832454:	49 03 be b0 4a 00 00 	add    rdi,QWORD PTR [r14+0x4ab0]
   18083245b:	48 8b cf             	mov    rcx,rdi
   18083245e:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180832461:	ff 50 30             	call   QWORD PTR [rax+0x30]
   180832464:	48 8d 57 10          	lea    rdx,[rdi+0x10]
   180832468:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
   18083246c:	e8 cf f8 47 00       	call   0x180cb1d40
   180832471:	8b 47 08             	mov    eax,DWORD PTR [rdi+0x8]
   180832474:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   180832478:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
   18083247b:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
   18083247f:	48 8b 50 38          	mov    rdx,QWORD PTR [rax+0x38]
   180832483:	48 8d 05 06 ad 00 00 	lea    rax,[rip+0xad06]        # 0x18083d190
   18083248a:	48 3b d0             	cmp    rdx,rax
   18083248d:	75 0b                	jne    0x18083249a
   18083248f:	e8 5c ac 00 00       	call   0x18083d0f0
   180832494:	44 89 7d 10          	mov    DWORD PTR [rbp+0x10],r15d
   180832498:	eb 02                	jmp    0x18083249c
   18083249a:	ff d2                	call   rdx
   18083249c:	8b 87 90 00 00 00    	mov    eax,DWORD PTR [rdi+0x90]
   1808324a2:	89 45 10             	mov    DWORD PTR [rbp+0x10],eax
   1808324a5:	48 8b 05 54 19 ff 02 	mov    rax,QWORD PTR [rip+0x2ff1954]        # 0x183823e00
   1808324ac:	8b 48 44             	mov    ecx,DWORD PTR [rax+0x44]
   1808324af:	41 ff 86 c0 4a 00 00 	inc    DWORD PTR [r14+0x4ac0]
   1808324b6:	41 8b 86 c0 4a 00 00 	mov    eax,DWORD PTR [r14+0x4ac0]
   1808324bd:	89 4d 88             	mov    DWORD PTR [rbp-0x78],ecx
   1808324c0:	3b 06                	cmp    eax,DWORD PTR [rsi]
   1808324c2:	7c 20                	jl     0x1808324e4
   1808324c4:	41 c7 86 c0 4a 00 00 	mov    DWORD PTR [r14+0x4ac0],0xffffffff
   1808324cb:	ff ff ff ff 
   1808324cf:	48 8b 05 32 01 43 03 	mov    rax,QWORD PTR [rip+0x3430132]        # 0x183c62608
   1808324d6:	44 38 78 58          	cmp    BYTE PTR [rax+0x58],r15b
   1808324da:	74 08                	je     0x1808324e4
   1808324dc:	49 8b ce             	mov    rcx,r14
   1808324df:	e8 dc 4c 01 00       	call   0x1808471c0
   1808324e4:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   1808324e8:	49 8b ce             	mov    rcx,r14
   1808324eb:	e8 a0 f7 ff ff       	call   0x180831c90
   1808324f0:	48 8b 05 11 02 43 03 	mov    rax,QWORD PTR [rip+0x3430211]        # 0x183c62708
   1808324f7:	8b 78 58             	mov    edi,DWORD PTR [rax+0x58]
   1808324fa:	85 ff                	test   edi,edi
   1808324fc:	78 24                	js     0x180832522
   1808324fe:	49 8b 4e 18          	mov    rcx,QWORD PTR [r14+0x18]
   180832502:	48 8d 95 90 00 00 00 	lea    rdx,[rbp+0x90]
   180832509:	e8 72 a0 ca 01       	call   0x1824dc580
   18083250e:	3b bd 90 00 00 00    	cmp    edi,DWORD PTR [rbp+0x90]
   180832514:	74 0c                	je     0x180832522
   180832516:	49 8b ce             	mov    rcx,r14
   180832519:	e8 72 81 fe ff       	call   0x18081a690
   18083251e:	84 c0                	test   al,al
   180832520:	74 12                	je     0x180832534
   180832522:	48 8b 05 3f 00 43 03 	mov    rax,QWORD PTR [rip+0x343003f]        # 0x183c62568
   180832529:	44 38 78 58          	cmp    BYTE PTR [rax+0x58],r15b
   18083252d:	74 05                	je     0x180832534
   18083252f:	40 b7 01             	mov    dil,0x1
   180832532:	eb 03                	jmp    0x180832537
   180832534:	40 32 ff             	xor    dil,dil
   180832537:	48 8b 0d ca e2 ae 03 	mov    rcx,QWORD PTR [rip+0x3aee2ca]        # 0x184320808
   18083253e:	e8 2d 4f 1f 00       	call   0x180a27470
   180832543:	84 c0                	test   al,al
   180832545:	74 33                	je     0x18083257a
   180832547:	40 84 ff             	test   dil,dil
   18083254a:	75 2e                	jne    0x18083257a
   18083254c:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   180832551:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   180832555:	e8 36 a0 02 00       	call   0x18085c590
   18083255a:	48 8b 05 f7 ff 42 03 	mov    rax,QWORD PTR [rip+0x342fff7]        # 0x183c62558
   180832561:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   180832566:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   18083256a:	f3 0f 10 40 58       	movss  xmm0,DWORD PTR [rax+0x58]
   18083256f:	f3 0f 11 44 24 40    	movss  DWORD PTR [rsp+0x40],xmm0
   180832575:	e8 a6 97 02 00       	call   0x18085bd20
   18083257a:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
   18083257e:	48 8d 3d 4b 3b f5 02 	lea    rdi,[rip+0x2f53b4b]        # 0x1837860d0
   180832585:	48 85 c9             	test   rcx,rcx
   180832588:	48 8b c7             	mov    rax,rdi
   18083258b:	48 0f 45 c1          	cmovne rax,rcx
   18083258f:	f3 0f 10 40 58       	movss  xmm0,DWORD PTR [rax+0x58]
   180832594:	0f 2f c6             	comiss xmm0,xmm6
   180832597:	76 07                	jbe    0x1808325a0
   180832599:	ba 08 00 00 00       	mov    edx,0x8
   18083259e:	eb 13                	jmp    0x1808325b3
   1808325a0:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   1808325a4:	e8 c7 f9 fc ff       	call   0x180801f70
   1808325a9:	0f 2f f0             	comiss xmm6,xmm0
   1808325ac:	76 11                	jbe    0x1808325bf
   1808325ae:	ba 10 00 00 00       	mov    edx,0x10
   1808325b3:	41 b0 01             	mov    r8b,0x1
   1808325b6:	48 8d 4d f0          	lea    rcx,[rbp-0x10]
   1808325ba:	e8 d1 06 8c 00       	call   0x1810f2c90
   1808325bf:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
   1808325c3:	48 8b c7             	mov    rax,rdi
   1808325c6:	48 85 c9             	test   rcx,rcx
   1808325c9:	48 0f 45 c1          	cmovne rax,rcx
   1808325cd:	f3 0f 10 40 5c       	movss  xmm0,DWORD PTR [rax+0x5c]
   1808325d2:	0f 2f c6             	comiss xmm0,xmm6
   1808325d5:	76 07                	jbe    0x1808325de
   1808325d7:	ba 00 02 00 00       	mov    edx,0x200
   1808325dc:	eb 13                	jmp    0x1808325f1
   1808325de:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
   1808325e2:	e8 a9 f9 fc ff       	call   0x180801f90
   1808325e7:	0f 2f f0             	comiss xmm6,xmm0
   1808325ea:	76 11                	jbe    0x1808325fd
   1808325ec:	ba 00 04 00 00       	mov    edx,0x400
   1808325f1:	41 b0 01             	mov    r8b,0x1
   1808325f4:	48 8d 4d f0          	lea    rcx,[rbp-0x10]
   1808325f8:	e8 93 06 8c 00       	call   0x1810f2c90
   1808325fd:	49 8b 46 18          	mov    rax,QWORD PTR [r14+0x18]
   180832601:	8b 90 38 0d 00 00    	mov    edx,DWORD PTR [rax+0xd38]
   180832607:	83 fa ff             	cmp    edx,0xffffffff
   18083260a:	74 4c                	je     0x180832658
   18083260c:	4c 8b 05 3d 99 19 03 	mov    r8,QWORD PTR [rip+0x319993d]        # 0x1839cbf50
   180832613:	4d 85 c0             	test   r8,r8
   180832616:	74 40                	je     0x180832658
   180832618:	83 fa fe             	cmp    edx,0xfffffffe
   18083261b:	74 30                	je     0x18083264d
   18083261d:	8b ca                	mov    ecx,edx
   18083261f:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   180832625:	8b c1                	mov    eax,ecx
   180832627:	48 c1 e8 09          	shr    rax,0x9
   18083262b:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   18083262f:	4d 85 c9             	test   r9,r9
   180832632:	74 19                	je     0x18083264d
   180832634:	8b c1                	mov    eax,ecx
   180832636:	25 ff 01 00 00       	and    eax,0x1ff
   18083263b:	48 6b c8 70          	imul   rcx,rax,0x70
   18083263f:	49 03 c9             	add    rcx,r9
   180832642:	74 09                	je     0x18083264d
   180832644:	39 51 10             	cmp    DWORD PTR [rcx+0x10],edx
   180832647:	49 0f 45 cf          	cmovne rcx,r15
   18083264b:	eb 03                	jmp    0x180832650
   18083264d:	49 8b cf             	mov    rcx,r15
   180832650:	48 85 c9             	test   rcx,rcx
   180832653:	74 03                	je     0x180832658
   180832655:	4c 8b 39             	mov    r15,QWORD PTR [rcx]
   180832658:	f3 0f 10 05 ac 4d 1a 	movss  xmm0,DWORD PTR [rip+0x21a4dac]        # 0x1829d740c
   18083265f:	02 
   180832660:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   180832664:	45 33 c9             	xor    r9d,r9d
   180832667:	f3 0f 11 44 24 20    	movss  DWORD PTR [rsp+0x20],xmm0
   18083266d:	41 b8 01 00 00 00    	mov    r8d,0x1
   180832673:	49 8b cf             	mov    rcx,r15
   180832676:	e8 65 55 39 01       	call   0x181bc7be0
   18083267b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
   18083267f:	48 8d 0d 8a ed fc 02 	lea    rcx,[rip+0x2fced8a]        # 0x183801410
   180832686:	48 85 c0             	test   rax,rax
   180832689:	48 0f 45 f8          	cmovne rdi,rax
   18083268d:	48 8b 47 40          	mov    rax,QWORD PTR [rdi+0x40]
   180832691:	48 85 c0             	test   rax,rax
   180832694:	48 0f 45 c8          	cmovne rcx,rax
   180832698:	f3 0f 10 59 20       	movss  xmm3,DWORD PTR [rcx+0x20]
   18083269d:	f3 0f 10 51 1c       	movss  xmm2,DWORD PTR [rcx+0x1c]
   1808326a2:	f3 0f 10 49 18       	movss  xmm1,DWORD PTR [rcx+0x18]
   1808326a7:	48 8d 4c 24 40       	lea    rcx,[rsp+0x40]
   1808326ac:	e8 cf d3 a1 ff       	call   0x18024fa80
   1808326b1:	f2 0f 10 44 24 40    	movsd  xmm0,QWORD PTR [rsp+0x40]
   1808326b7:	8b 44 24 48          	mov    eax,DWORD PTR [rsp+0x48]
   1808326bb:	f2 41 0f 11 86 2c 49 	movsd  QWORD PTR [r14+0x492c],xmm0
   1808326c2:	00 00 
   1808326c4:	41 89 86 34 49 00 00 	mov    DWORD PTR [r14+0x4934],eax
   1808326cb:	eb 18                	jmp    0x1808326e5
   1808326cd:	48 8b 05 2c 17 ff 02 	mov    rax,QWORD PTR [rip+0x2ff172c]        # 0x183823e00
   1808326d4:	49 8b 8e 90 4b 00 00 	mov    rcx,QWORD PTR [r14+0x4b90]
   1808326db:	f3 0f 10 48 54       	movss  xmm1,DWORD PTR [rax+0x54]
   1808326e0:	e8 9b fe fe ff       	call   0x180822580
   1808326e5:	48 8d 4d 90          	lea    rcx,[rbp-0x70]
   1808326e9:	e8 02 e1 47 00       	call   0x180cb07f0
   1808326ee:	0f 28 b4 24 50 01 00 	movaps xmm6,XMMWORD PTR [rsp+0x150]
   1808326f5:	00 
   1808326f6:	48 8b bc 24 a0 01 00 	mov    rdi,QWORD PTR [rsp+0x1a0]
   1808326fd:	00 
   1808326fe:	48 8b b4 24 98 01 00 	mov    rsi,QWORD PTR [rsp+0x198]
   180832705:	00 
   180832706:	4c 89 6d 80          	mov    QWORD PTR [rbp-0x80],r13
   18083270a:	4c 8b ac 24 60 01 00 	mov    r13,QWORD PTR [rsp+0x160]
   180832711:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180832712 <.text+0x831712>:
   180832712:	ff d3                	call   rbx
   180832714:	48 81 c4 68 01 00 00 	add    rsp,0x168
   18083271b:	41 5f                	pop    r15
   18083271d:	41 5e                	pop    r14
   18083271f:	5b                   	pop    rbx
   180832720:	5d                   	pop    rbp
   180832721:	c3                   	ret

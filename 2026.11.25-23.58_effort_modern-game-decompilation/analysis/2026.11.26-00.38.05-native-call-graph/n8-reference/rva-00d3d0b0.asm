
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3d0b0 <.text+0xd3c0b0>:
   180d3d0b0:	40 55                	rex push rbp
   180d3d0b2:	41 56                	push   r14
   180d3d0b4:	41 57                	push   r15
   180d3d0b6:	48 8d 6c 24 b9       	lea    rbp,[rsp-0x47]
   180d3d0bb:	48 81 ec 00 01 00 00 	sub    rsp,0x100
   180d3d0c2:	4c 8b f1             	mov    r14,rcx
   180d3d0c5:	e8 f6 07 9b ff       	call   0x1806ed8c0
   180d3d0ca:	4c 8b f8             	mov    r15,rax
   180d3d0cd:	48 85 c0             	test   rax,rax
   180d3d0d0:	0f 84 ef 04 00 00    	je     0x180d3d5c5
   180d3d0d6:	0f b6 80 f1 02 00 00 	movzx  eax,BYTE PTR [rax+0x2f1]
   180d3d0dd:	fe c8                	dec    al
   180d3d0df:	3c 01                	cmp    al,0x1
   180d3d0e1:	0f 87 de 04 00 00    	ja     0x180d3d5c5
   180d3d0e7:	f3 0f 10 15 31 a2 c9 	movss  xmm2,DWORD PTR [rip+0x1c9a231]        # 0x1829d7320
   180d3d0ee:	01 
   180d3d0ef:	49 8d 96 18 01 00 00 	lea    rdx,[r14+0x118]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3d0f6 <.text+0xd3c0f6>:
   180d3d0f6:	48 89 9c 24 20 01 00 	mov    QWORD PTR [rsp+0x120],rbx
   180d3d0fd:	00 
   180d3d0fe:	48 8d 4d 7f          	lea    rcx,[rbp+0x7f]
   180d3d102:	48 89 bc 24 f0 00 00 	mov    QWORD PTR [rsp+0xf0],rdi
   180d3d109:	00 
   180d3d10a:	48 89 b4 24 f8 00 00 	mov    QWORD PTR [rsp+0xf8],rsi
   180d3d111:	00 
   180d3d112:	4c 89 a4 24 e8 00 00 	mov    QWORD PTR [rsp+0xe8],r12
   180d3d119:	00 
   180d3d11a:	e8 61 4f 51 ff       	call   0x180252080
   180d3d11f:	49 8b 4e 38          	mov    rcx,QWORD PTR [r14+0x38]
   180d3d123:	48 8b d8             	mov    rbx,rax
   180d3d126:	48 8b 51 10          	mov    rdx,QWORD PTR [rcx+0x10]
   180d3d12a:	48 8d 4d 77          	lea    rcx,[rbp+0x77]
   180d3d12e:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180d3d131:	e8 ea 11 cd ff       	call   0x180a0e320
   180d3d136:	4c 8d 45 77          	lea    r8,[rbp+0x77]
   180d3d13a:	48 8b cb             	mov    rcx,rbx
   180d3d13d:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   180d3d141:	e8 7a 68 51 ff       	call   0x1802539c0
   180d3d146:	80 38 00             	cmp    BYTE PTR [rax],0x0
   180d3d149:	0f 8e e1 00 00 00    	jle    0x180d3d230
   180d3d14f:	49 63 8e 00 01 00 00 	movsxd rcx,DWORD PTR [r14+0x100]
   180d3d156:	8d 59 ff             	lea    ebx,[rcx-0x1]
   180d3d159:	85 db                	test   ebx,ebx
   180d3d15b:	0f 88 c3 00 00 00    	js     0x180d3d224
   180d3d161:	4c 8b 0d e8 ed c8 02 	mov    r9,QWORD PTR [rip+0x2c8ede8]        # 0x1839cbf50
   180d3d168:	48 8b f9             	mov    rdi,rcx
   180d3d16b:	48 63 c3             	movsxd rax,ebx
   180d3d16e:	48 c1 e7 02          	shl    rdi,0x2
   180d3d172:	33 f6                	xor    esi,esi
   180d3d174:	4c 8d 3c 85 00 00 00 	lea    r15,[rax*4+0x0]
   180d3d17b:	00 
   180d3d17c:	4d 8b e7             	mov    r12,r15
   180d3d17f:	90                   	nop
   180d3d180:	49 8b 86 08 01 00 00 	mov    rax,QWORD PTR [r14+0x108]
   180d3d187:	41 8b 14 07          	mov    edx,DWORD PTR [r15+rax*1]
   180d3d18b:	83 fa ff             	cmp    edx,0xffffffff
   180d3d18e:	74 47                	je     0x180d3d1d7
   180d3d190:	4d 85 c9             	test   r9,r9
   180d3d193:	74 42                	je     0x180d3d1d7
   180d3d195:	83 fa fe             	cmp    edx,0xfffffffe
   180d3d198:	74 30                	je     0x180d3d1ca
   180d3d19a:	8b ca                	mov    ecx,edx
   180d3d19c:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   180d3d1a2:	8b c1                	mov    eax,ecx
   180d3d1a4:	48 c1 e8 09          	shr    rax,0x9
   180d3d1a8:	4d 8b 04 c1          	mov    r8,QWORD PTR [r9+rax*8]
   180d3d1ac:	4d 85 c0             	test   r8,r8
   180d3d1af:	74 19                	je     0x180d3d1ca
   180d3d1b1:	8b c1                	mov    eax,ecx
   180d3d1b3:	25 ff 01 00 00       	and    eax,0x1ff
   180d3d1b8:	48 6b c8 70          	imul   rcx,rax,0x70
   180d3d1bc:	49 03 c8             	add    rcx,r8
   180d3d1bf:	74 09                	je     0x180d3d1ca
   180d3d1c1:	39 51 10             	cmp    DWORD PTR [rcx+0x10],edx
   180d3d1c4:	48 0f 45 ce          	cmovne rcx,rsi
   180d3d1c8:	eb 03                	jmp    0x180d3d1cd
   180d3d1ca:	48 8b ce             	mov    rcx,rsi
   180d3d1cd:	48 85 c9             	test   rcx,rcx
   180d3d1d0:	74 05                	je     0x180d3d1d7
   180d3d1d2:	48 39 31             	cmp    QWORD PTR [rcx],rsi
   180d3d1d5:	75 38                	jne    0x180d3d20f
   180d3d1d7:	41 8b 8e 00 01 00 00 	mov    ecx,DWORD PTR [r14+0x100]
   180d3d1de:	2b cb                	sub    ecx,ebx
   180d3d1e0:	ff c9                	dec    ecx
   180d3d1e2:	85 c9                	test   ecx,ecx
   180d3d1e4:	7e 1b                	jle    0x180d3d201
   180d3d1e6:	49 8b 86 08 01 00 00 	mov    rax,QWORD PTR [r14+0x108]
   180d3d1ed:	4c 63 c1             	movsxd r8,ecx
   180d3d1f0:	49 c1 e0 02          	shl    r8,0x2
   180d3d1f4:	48 8d 14 07          	lea    rdx,[rdi+rax*1]
   180d3d1f8:	49 8d 0c 04          	lea    rcx,[r12+rax*1]
   180d3d1fc:	e8 ff de bd 01       	call   0x18291b100
   180d3d201:	41 ff 8e 00 01 00 00 	dec    DWORD PTR [r14+0x100]
   180d3d208:	4c 8b 0d 41 ed c8 02 	mov    r9,QWORD PTR [rip+0x2c8ed41]        # 0x1839cbf50
   180d3d20f:	48 83 ef 04          	sub    rdi,0x4
   180d3d213:	49 83 ec 04          	sub    r12,0x4
   180d3d217:	49 83 ef 04          	sub    r15,0x4
   180d3d21b:	83 eb 01             	sub    ebx,0x1
   180d3d21e:	0f 89 5c ff ff ff    	jns    0x180d3d180
   180d3d224:	41 8b 86 00 01 00 00 	mov    eax,DWORD PTR [r14+0x100]
   180d3d22b:	e9 43 01 00 00       	jmp    0x180d3d373
   180d3d230:	49 8b 46 38          	mov    rax,QWORD PTR [r14+0x38]
   180d3d234:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3d238 <.text+0xd3c238>:
   180d3d238:	4c 89 ac 24 e0 00 00 	mov    QWORD PTR [rsp+0xe0],r13
   180d3d23f:	00 
   180d3d240:	0f 29 b4 24 d0 00 00 	movaps XMMWORD PTR [rsp+0xd0],xmm6
   180d3d247:	00 
   180d3d248:	0f 29 bc 24 c0 00 00 	movaps XMMWORD PTR [rsp+0xc0],xmm7
   180d3d24f:	00 
   180d3d250:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3d254 <.text+0xd3c254>:
   180d3d254:	44 0f 29 84 24 b0 00 	movaps XMMWORD PTR [rsp+0xb0],xmm8
   180d3d25b:	00 00 
   180d3d25d:	44 0f 29 8c 24 a0 00 	movaps XMMWORD PTR [rsp+0xa0],xmm9
   180d3d264:	00 00 
   180d3d266:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180d3d269:	e8 b2 10 cd ff       	call   0x180a0e320
   180d3d26e:	65 48 8b 04 25 58 00 	mov    rax,QWORD PTR gs:0x58
   180d3d275:	00 00 
   180d3d277:	8b 0d 83 e9 86 03    	mov    ecx,DWORD PTR [rip+0x386e983]        # 0x1845abc00
   180d3d27d:	f3 0f 10 45 6f       	movss  xmm0,DWORD PTR [rbp+0x6f]
   180d3d282:	f3 41 0f 11 86 18 01 	movss  DWORD PTR [r14+0x118],xmm0
   180d3d289:	00 00 
   180d3d28b:	49 8b bf 20 03 00 00 	mov    rdi,QWORD PTR [r15+0x320]
   180d3d292:	48 8b 1c c8          	mov    rbx,QWORD PTR [rax+rcx*8]
   180d3d296:	4d 8b a7 e0 03 00 00 	mov    r12,QWORD PTR [r15+0x3e0]
   180d3d29d:	41 bd 48 4b 00 00    	mov    r13d,0x4b48
   180d3d2a3:	42 8b 04 2b          	mov    eax,DWORD PTR [rbx+r13*1]
   180d3d2a7:	39 05 9b 0d ca 02    	cmp    DWORD PTR [rip+0x2ca0d9b],eax        # 0x1839de048
   180d3d2ad:	0f 8f 90 03 00 00    	jg     0x180d3d643
   180d3d2b3:	42 8b 04 2b          	mov    eax,DWORD PTR [rbx+r13*1]
   180d3d2b7:	33 f6                	xor    esi,esi
   180d3d2b9:	39 05 c1 0d ca 02    	cmp    DWORD PTR [rip+0x2ca0dc1],eax        # 0x1839de080
   180d3d2bf:	45 0f 57 c0          	xorps  xmm8,xmm8
   180d3d2c3:	0f 8f 0b 03 00 00    	jg     0x180d3d5d4
   180d3d2c9:	f3 0f 10 05 f3 a0 c9 	movss  xmm0,DWORD PTR [rip+0x1c9a0f3]        # 0x1829d73c4
   180d3d2d0:	01 
   180d3d2d1:	4c 8d 0d 78 0d ca 02 	lea    r9,[rip+0x2ca0d78]        # 0x1839de050
   180d3d2d8:	41 b8 54 00 00 00    	mov    r8d,0x54
   180d3d2de:	f3 0f 11 44 24 20    	movss  DWORD PTR [rsp+0x20],xmm0
   180d3d2e4:	48 8d 55 c7          	lea    rdx,[rbp-0x39]
   180d3d2e8:	49 8b cc             	mov    rcx,r12
   180d3d2eb:	e8 20 0e bd 00       	call   0x18190e110
   180d3d2f0:	39 75 c7             	cmp    DWORD PTR [rbp-0x39],esi
   180d3d2f3:	74 07                	je     0x180d3d2fc
   180d3d2f5:	f3 0f 10 75 d7       	movss  xmm6,DWORD PTR [rbp-0x29]
   180d3d2fa:	eb 08                	jmp    0x180d3d304
   180d3d2fc:	f3 0f 10 35 40 0d ca 	movss  xmm6,DWORD PTR [rip+0x2ca0d40]        # 0x1839de044
   180d3d303:	02 
   180d3d304:	44 0f 28 ce          	movaps xmm9,xmm6
   180d3d308:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   180d3d30c:	f3 44 0f 59 8f 28 03 	mulss  xmm9,DWORD PTR [rdi+0x328]
   180d3d313:	00 00 
   180d3d315:	48 8d 4d 77          	lea    rcx,[rbp+0x77]
   180d3d319:	f3 0f 59 b7 24 03 00 	mulss  xmm6,DWORD PTR [rdi+0x324]
   180d3d320:	00 
   180d3d321:	f3 44 0f 11 4d 77    	movss  DWORD PTR [rbp+0x77],xmm9
   180d3d327:	f3 0f 11 75 6f       	movss  DWORD PTR [rbp+0x6f],xmm6
   180d3d32c:	e8 2f 95 50 ff       	call   0x180246860
   180d3d331:	0f 28 f8             	movaps xmm7,xmm0
   180d3d334:	4d 8d a6 00 01 00 00 	lea    r12,[r14+0x100]
   180d3d33b:	41 0f 2e f8          	ucomiss xmm7,xmm8
   180d3d33f:	44 0f 28 84 24 b0 00 	movaps xmm8,XMMWORD PTR [rsp+0xb0]
   180d3d346:	00 00 
   180d3d348:	7a 56                	jp     0x180d3d3a0

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3d34a <.text+0xd3c34a>:
   180d3d34a:	75 54                	jne    0x180d3d3a0
   180d3d34c:	41 89 34 24          	mov    DWORD PTR [r12],esi
   180d3d350:	33 c0                	xor    eax,eax
   180d3d352:	0f 28 bc 24 c0 00 00 	movaps xmm7,XMMWORD PTR [rsp+0xc0]
   180d3d359:	00 
   180d3d35a:	0f 28 b4 24 d0 00 00 	movaps xmm6,XMMWORD PTR [rsp+0xd0]
   180d3d361:	00 
   180d3d362:	4c 8b ac 24 e0 00 00 	mov    r13,QWORD PTR [rsp+0xe0]
   180d3d369:	00 
   180d3d36a:	44 0f 28 8c 24 a0 00 	movaps xmm9,XMMWORD PTR [rsp+0xa0]
   180d3d371:	00 00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3d373 <.text+0xd3c373>:
   180d3d373:	48 8b b4 24 f8 00 00 	mov    rsi,QWORD PTR [rsp+0xf8]
   180d3d37a:	00 
   180d3d37b:	4c 8b a4 24 e8 00 00 	mov    r12,QWORD PTR [rsp+0xe8]
   180d3d382:	00 
   180d3d383:	48 8b 9c 24 20 01 00 	mov    rbx,QWORD PTR [rsp+0x120]
   180d3d38a:	00 
   180d3d38b:	48 8b bc 24 f0 00 00 	mov    rdi,QWORD PTR [rsp+0xf0]
   180d3d392:	00 
   180d3d393:	48 81 c4 00 01 00 00 	add    rsp,0x100
   180d3d39a:	41 5f                	pop    r15
   180d3d39c:	41 5e                	pop    r14
   180d3d39e:	5d                   	pop    rbp
   180d3d39f:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3d3a0 <.text+0xd3c3a0>:
   180d3d3a0:	ba 21 00 00 00       	mov    edx,0x21
   180d3d3a5:	48 89 75 af          	mov    QWORD PTR [rbp-0x51],rsi
   180d3d3a9:	49 8b cf             	mov    rcx,r15
   180d3d3ac:	48 89 75 b7          	mov    QWORD PTR [rbp-0x49],rsi
   180d3d3b0:	89 75 a7             	mov    DWORD PTR [rbp-0x59],esi
   180d3d3b3:	e8 38 2f 0e 00       	call   0x180e202f0
   180d3d3b8:	49 8b 0e             	mov    rcx,QWORD PTR [r14]
   180d3d3bb:	48 8d 55 97          	lea    rdx,[rbp-0x69]
   180d3d3bf:	41 8b be 50 01 00 00 	mov    edi,DWORD PTR [r14+0x150]
   180d3d3c6:	0f b6 d8             	movzx  ebx,al
   180d3d3c9:	4c 8b 81 f0 00 00 00 	mov    r8,QWORD PTR [rcx+0xf0]
   180d3d3d0:	49 8b ce             	mov    rcx,r14
   180d3d3d3:	41 ff d0             	call   r8
   180d3d3d6:	41 0f b6 8f 48 03 00 	movzx  ecx,BYTE PTR [r15+0x348]
   180d3d3dd:	00 
   180d3d3de:	8b d3                	mov    edx,ebx
   180d3d3e0:	83 f2 01             	xor    edx,0x1
   180d3d3e3:	c7 44 24 48 ff ff ff 	mov    DWORD PTR [rsp+0x48],0x7fffffff
   180d3d3ea:	7f 
   180d3d3eb:	c1 e2 06             	shl    edx,0x6
   180d3d3ee:	4d 8b cf             	mov    r9,r15
   180d3d3f1:	83 c2 04             	add    edx,0x4
   180d3d3f4:	48 89 74 24 40       	mov    QWORD PTR [rsp+0x40],rsi
   180d3d3f9:	89 74 24 38          	mov    DWORD PTR [rsp+0x38],esi
   180d3d3fd:	0f 28 d7             	movaps xmm2,xmm7
   180d3d400:	89 54 24 30          	mov    DWORD PTR [rsp+0x30],edx
   180d3d404:	48 8d 55 a7          	lea    rdx,[rbp-0x59]
   180d3d408:	89 7c 24 28          	mov    DWORD PTR [rsp+0x28],edi
   180d3d40c:	48 89 54 24 20       	mov    QWORD PTR [rsp+0x20],rdx
   180d3d411:	48 8b d0             	mov    rdx,rax
   180d3d414:	e8 47 87 f0 ff       	call   0x180c45b60
   180d3d419:	48 8d 4d a7          	lea    rcx,[rbp-0x59]
   180d3d41d:	e8 6e 2f f1 ff       	call   0x180c50390
   180d3d422:	48 8b 7d af          	mov    rdi,QWORD PTR [rbp-0x51]
   180d3d426:	48 63 45 a7          	movsxd rax,DWORD PTR [rbp-0x59]
   180d3d42a:	41 89 34 24          	mov    DWORD PTR [r12],esi
   180d3d42e:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180d3d432:	4c 8d 2c 8f          	lea    r13,[rdi+rcx*4]
   180d3d436:	49 3b fd             	cmp    rdi,r13
   180d3d439:	0f 84 29 01 00 00    	je     0x180d3d568
   180d3d43f:	90                   	nop
   180d3d440:	8b 17                	mov    edx,DWORD PTR [rdi]
   180d3d442:	83 fa ff             	cmp    edx,0xffffffff
   180d3d445:	74 4e                	je     0x180d3d495
   180d3d447:	4c 8b 05 02 eb c8 02 	mov    r8,QWORD PTR [rip+0x2c8eb02]        # 0x1839cbf50
   180d3d44e:	4d 85 c0             	test   r8,r8
   180d3d451:	74 42                	je     0x180d3d495
   180d3d453:	83 fa fe             	cmp    edx,0xfffffffe
   180d3d456:	74 30                	je     0x180d3d488
   180d3d458:	8b ca                	mov    ecx,edx
   180d3d45a:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   180d3d460:	8b c1                	mov    eax,ecx
   180d3d462:	48 c1 e8 09          	shr    rax,0x9
   180d3d466:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180d3d46a:	4d 85 c9             	test   r9,r9
   180d3d46d:	74 19                	je     0x180d3d488
   180d3d46f:	8b c1                	mov    eax,ecx
   180d3d471:	25 ff 01 00 00       	and    eax,0x1ff
   180d3d476:	48 6b c8 70          	imul   rcx,rax,0x70
   180d3d47a:	49 03 c9             	add    rcx,r9
   180d3d47d:	74 09                	je     0x180d3d488
   180d3d47f:	39 51 10             	cmp    DWORD PTR [rcx+0x10],edx
   180d3d482:	48 0f 45 ce          	cmovne rcx,rsi
   180d3d486:	eb 03                	jmp    0x180d3d48b
   180d3d488:	48 8b ce             	mov    rcx,rsi
   180d3d48b:	48 85 c9             	test   rcx,rcx
   180d3d48e:	74 05                	je     0x180d3d495
   180d3d490:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
   180d3d493:	eb 03                	jmp    0x180d3d498
   180d3d495:	48 8b de             	mov    rbx,rsi
   180d3d498:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180d3d49b:	48 8b cb             	mov    rcx,rbx
   180d3d49e:	ff 90 38 05 00 00    	call   QWORD PTR [rax+0x538]
   180d3d4a4:	84 c0                	test   al,al
   180d3d4a6:	74 05                	je     0x180d3d4ad
   180d3d4a8:	0f 28 ce             	movaps xmm1,xmm6
   180d3d4ab:	eb 04                	jmp    0x180d3d4b1
   180d3d4ad:	41 0f 28 c9          	movaps xmm1,xmm9
   180d3d4b1:	f3 0f 10 47 04       	movss  xmm0,DWORD PTR [rdi+0x4]
   180d3d4b6:	0f 2f c1             	comiss xmm0,xmm1
   180d3d4b9:	0f 87 91 00 00 00    	ja     0x180d3d550
   180d3d4bf:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180d3d4c2:	48 8b cb             	mov    rcx,rbx
   180d3d4c5:	ff 90 60 05 00 00    	call   QWORD PTR [rax+0x560]
   180d3d4cb:	84 c0                	test   al,al
   180d3d4cd:	74 23                	je     0x180d3d4f2
   180d3d4cf:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180d3d4d2:	48 8b cb             	mov    rcx,rbx
   180d3d4d5:	ff 90 70 05 00 00    	call   QWORD PTR [rax+0x570]
   180d3d4db:	49 8b d7             	mov    rdx,r15
   180d3d4de:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d3d4e1:	4c 8b 81 f8 09 00 00 	mov    r8,QWORD PTR [rcx+0x9f8]
   180d3d4e8:	48 8b c8             	mov    rcx,rax
   180d3d4eb:	41 ff d0             	call   r8
   180d3d4ee:	84 c0                	test   al,al
   180d3d4f0:	74 5e                	je     0x180d3d550
   180d3d4f2:	49 8b 07             	mov    rax,QWORD PTR [r15]
   180d3d4f5:	48 8b d3             	mov    rdx,rbx
   180d3d4f8:	49 8b cf             	mov    rcx,r15
   180d3d4fb:	ff 90 48 10 00 00    	call   QWORD PTR [rax+0x1048]
   180d3d501:	84 c0                	test   al,al
   180d3d503:	74 4b                	je     0x180d3d550
   180d3d505:	48 8b 4b 10          	mov    rcx,QWORD PTR [rbx+0x10]
   180d3d509:	48 85 c9             	test   rcx,rcx
   180d3d50c:	74 2e                	je     0x180d3d53c
   180d3d50e:	44 8b 41 10          	mov    r8d,DWORD PTR [rcx+0x10]
   180d3d512:	ba ff 7f 00 00       	mov    edx,0x7fff
   180d3d517:	8b 49 30             	mov    ecx,DWORD PTR [rcx+0x30]
   180d3d51a:	41 8b c0             	mov    eax,r8d
   180d3d51d:	83 e1 01             	and    ecx,0x1
   180d3d520:	c1 e8 0f             	shr    eax,0xf
   180d3d523:	2b c1                	sub    eax,ecx
   180d3d525:	41 8b c8             	mov    ecx,r8d
   180d3d528:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   180d3d52e:	c1 e0 0f             	shl    eax,0xf
   180d3d531:	41 83 f8 ff          	cmp    r8d,0xffffffff
   180d3d535:	0f 45 d1             	cmovne edx,ecx
   180d3d538:	0b c2                	or     eax,edx
   180d3d53a:	eb 05                	jmp    0x180d3d541
   180d3d53c:	b8 ff ff ff ff       	mov    eax,0xffffffff
   180d3d541:	48 8d 55 6f          	lea    rdx,[rbp+0x6f]
   180d3d545:	89 45 6f             	mov    DWORD PTR [rbp+0x6f],eax
   180d3d548:	49 8b cc             	mov    rcx,r12
   180d3d54b:	e8 70 6d 51 ff       	call   0x1802542c0
   180d3d550:	48 83 c7 0c          	add    rdi,0xc
   180d3d554:	49 3b fd             	cmp    rdi,r13
   180d3d557:	0f 85 e3 fe ff ff    	jne    0x180d3d440
   180d3d55d:	48 8b 7d af          	mov    rdi,QWORD PTR [rbp-0x51]
   180d3d561:	4d 8d a6 00 01 00 00 	lea    r12,[r14+0x100]
   180d3d568:	8b 45 bb             	mov    eax,DWORD PTR [rbp-0x45]
   180d3d56b:	41 8b 1c 24          	mov    ebx,DWORD PTR [r12]
   180d3d56f:	89 75 a7             	mov    DWORD PTR [rbp-0x59],esi
   180d3d572:	a9 00 00 00 c0       	test   eax,0xc0000000
   180d3d577:	75 45                	jne    0x180d3d5be
   180d3d579:	48 85 ff             	test   rdi,rdi
   180d3d57c:	74 1d                	je     0x180d3d59b
   180d3d57e:	48 8b 05 93 5f c6 01 	mov    rax,QWORD PTR [rip+0x1c65f93]        # 0x1829a3518
   180d3d585:	48 8b d7             	mov    rdx,rdi
   180d3d588:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d3d58b:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d3d58e:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180d3d591:	8b 45 bb             	mov    eax,DWORD PTR [rbp-0x45]
   180d3d594:	48 8b fe             	mov    rdi,rsi
   180d3d597:	48 89 75 af          	mov    QWORD PTR [rbp-0x51],rsi
   180d3d59b:	89 75 b7             	mov    DWORD PTR [rbp-0x49],esi
   180d3d59e:	a9 00 00 00 c0       	test   eax,0xc0000000
   180d3d5a3:	75 19                	jne    0x180d3d5be
   180d3d5a5:	48 85 ff             	test   rdi,rdi
   180d3d5a8:	74 14                	je     0x180d3d5be
   180d3d5aa:	48 8b 0d 67 5f c6 01 	mov    rcx,QWORD PTR [rip+0x1c65f67]        # 0x1829a3518
   180d3d5b1:	48 8b d7             	mov    rdx,rdi
   180d3d5b4:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   180d3d5b7:	4c 8b 01             	mov    r8,QWORD PTR [rcx]
   180d3d5ba:	41 ff 50 18          	call   QWORD PTR [r8+0x18]
   180d3d5be:	8b c3                	mov    eax,ebx
   180d3d5c0:	e9 8d fd ff ff       	jmp    0x180d3d352

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3d5c5 <.text+0xd3c5c5>:
   180d3d5c5:	33 c0                	xor    eax,eax
   180d3d5c7:	48 81 c4 00 01 00 00 	add    rsp,0x100
   180d3d5ce:	41 5f                	pop    r15
   180d3d5d0:	41 5e                	pop    r14
   180d3d5d2:	5d                   	pop    rbp
   180d3d5d3:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d3d5d4 <.text+0xd3c5d4>:
   180d3d5d4:	48 8d 0d a5 0a ca 02 	lea    rcx,[rip+0x2ca0aa5]        # 0x1839de080
   180d3d5db:	e8 dc fc b8 01       	call   0x1828cd2bc
   180d3d5e0:	83 3d 99 0a ca 02 ff 	cmp    DWORD PTR [rip+0x2ca0a99],0xffffffff        # 0x1839de080
   180d3d5e7:	0f 85 dc fc ff ff    	jne    0x180d3d2c9
   180d3d5ed:	f2 0f 10 05 bb b6 c8 	movsd  xmm0,QWORD PTR [rip+0x1c8b6bb]        # 0x1829c8cb0
   180d3d5f4:	01 
   180d3d5f5:	48 8d 0d 84 0a ca 02 	lea    rcx,[rip+0x2ca0a84]        # 0x1839de080
   180d3d5fc:	8b 05 b6 b6 c8 01    	mov    eax,DWORD PTR [rip+0x1c8b6b6]        # 0x1829c8cb8
   180d3d602:	f2 0f 11 05 5e 0a ca 	movsd  QWORD PTR [rip+0x2ca0a5e],xmm0        # 0x1839de068
   180d3d609:	02 
   180d3d60a:	48 c7 05 3b 0a ca 02 	mov    QWORD PTR [rip+0x2ca0a3b],0xffffffffffffffff        # 0x1839de050
   180d3d611:	ff ff ff ff 
   180d3d615:	c7 05 39 0a ca 02 ff 	mov    DWORD PTR [rip+0x2ca0a39],0xffffffff        # 0x1839de058
   180d3d61c:	ff ff ff 
   180d3d61f:	48 89 35 36 0a ca 02 	mov    QWORD PTR [rip+0x2ca0a36],rsi        # 0x1839de05c
   180d3d626:	89 35 38 0a ca 02    	mov    DWORD PTR [rip+0x2ca0a38],esi        # 0x1839de064
   180d3d62c:	89 05 3e 0a ca 02    	mov    DWORD PTR [rip+0x2ca0a3e],eax        # 0x1839de070
   180d3d632:	48 89 35 3f 0a ca 02 	mov    QWORD PTR [rip+0x2ca0a3f],rsi        # 0x1839de078
   180d3d639:	e8 12 fc b8 01       	call   0x1828cd250
   180d3d63e:	e9 86 fc ff ff       	jmp    0x180d3d2c9
   180d3d643:	48 8d 0d fe 09 ca 02 	lea    rcx,[rip+0x2ca09fe]        # 0x1839de048
   180d3d64a:	e8 6d fc b8 01       	call   0x1828cd2bc
   180d3d64f:	83 3d f2 09 ca 02 ff 	cmp    DWORD PTR [rip+0x2ca09f2],0xffffffff        # 0x1839de048
   180d3d656:	0f 85 57 fc ff ff    	jne    0x180d3d2b3
   180d3d65c:	48 8d 0d e5 09 ca 02 	lea    rcx,[rip+0x2ca09e5]        # 0x1839de048
   180d3d663:	c7 05 d7 09 ca 02 00 	mov    DWORD PTR [rip+0x2ca09d7],0x3f800000        # 0x1839de044
   180d3d66a:	00 80 3f 
   180d3d66d:	e8 de fb b8 01       	call   0x1828cd250
   180d3d672:	e9 3c fc ff ff       	jmp    0x180d3d2b3

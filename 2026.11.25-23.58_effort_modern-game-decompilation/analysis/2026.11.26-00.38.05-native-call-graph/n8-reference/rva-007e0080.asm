
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807e0080 <.text+0x7df080>:
   1807e0080:	4c 8b dc             	mov    r11,rsp
   1807e0083:	56                   	push   rsi
   1807e0084:	48 83 ec 70          	sub    rsp,0x70
   1807e0088:	48 8b 81 68 18 00 00 	mov    rax,QWORD PTR [rcx+0x1868]
   1807e008f:	48 8b f1             	mov    rsi,rcx
   1807e0092:	48 05 e0 10 00 00    	add    rax,0x10e0
   1807e0098:	0f 84 37 05 00 00    	je     0x1807e05d5

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807e009e <.text+0x7df09e>:
   1807e009e:	49 89 5b 10          	mov    QWORD PTR [r11+0x10],rbx
   1807e00a2:	49 89 6b 18          	mov    QWORD PTR [r11+0x18],rbp
   1807e00a6:	49 89 7b 20          	mov    QWORD PTR [r11+0x20],rdi
   1807e00aa:	4d 89 63 f0          	mov    QWORD PTR [r11-0x10],r12
   1807e00ae:	4d 89 6b e8          	mov    QWORD PTR [r11-0x18],r13
   1807e00b2:	4d 89 73 e0          	mov    QWORD PTR [r11-0x20],r14
   1807e00b6:	4d 89 7b d8          	mov    QWORD PTR [r11-0x28],r15

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807e00ba <.text+0x7df0ba>:
   1807e00ba:	0f 29 74 24 40       	movaps XMMWORD PTR [rsp+0x40],xmm6
   1807e00bf:	0f 29 7c 24 30       	movaps XMMWORD PTR [rsp+0x30],xmm7
   1807e00c4:	e8 a7 4a 00 00       	call   0x1807e4b70
   1807e00c9:	83 f8 03             	cmp    eax,0x3
   1807e00cc:	75 49                	jne    0x1807e0117
   1807e00ce:	48 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1868]
   1807e00d5:	e8 b6 ca 63 00       	call   0x180e1cb90
   1807e00da:	48 8b 56 10          	mov    rdx,QWORD PTR [rsi+0x10]
   1807e00de:	48 8d 8c 24 80 00 00 	lea    rcx,[rsp+0x80]
   1807e00e5:	00 
   1807e00e6:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
   1807e00ea:	f2 0f 11 86 78 17 00 	movsd  QWORD PTR [rsi+0x1778],xmm0
   1807e00f1:	00 
   1807e00f2:	c7 86 80 17 00 00 00 	mov    DWORD PTR [rsi+0x1780],0x0
   1807e00f9:	00 00 00 
   1807e00fc:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1807e00ff:	e8 1c e2 22 00       	call   0x180a0e320
   1807e0104:	f3 0f 10 84 24 80 00 	movss  xmm0,DWORD PTR [rsp+0x80]
   1807e010b:	00 00 
   1807e010d:	f3 0f 11 86 70 17 00 	movss  DWORD PTR [rsi+0x1770],xmm0
   1807e0114:	00 
   1807e0115:	eb 05                	jmp    0x1807e011c
   1807e0117:	83 f8 02             	cmp    eax,0x2
   1807e011a:	75 25                	jne    0x1807e0141
   1807e011c:	48 8b 56 10          	mov    rdx,QWORD PTR [rsi+0x10]
   1807e0120:	48 8d 8c 24 80 00 00 	lea    rcx,[rsp+0x80]
   1807e0127:	00 
   1807e0128:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1807e012b:	e8 f0 e1 22 00       	call   0x180a0e320
   1807e0130:	f3 0f 10 84 24 80 00 	movss  xmm0,DWORD PTR [rsp+0x80]
   1807e0137:	00 00 
   1807e0139:	f3 0f 11 86 74 17 00 	movss  DWORD PTR [rsi+0x1774],xmm0
   1807e0140:	00 
   1807e0141:	48 8b 05 b8 3c 04 03 	mov    rax,QWORD PTR [rip+0x3043cb8]        # 0x183823e00
   1807e0148:	48 8d be c0 17 00 00 	lea    rdi,[rsi+0x17c0]
   1807e014f:	48 85 ff             	test   rdi,rdi
   1807e0152:	48 8d 6f 20          	lea    rbp,[rdi+0x20]
   1807e0156:	4c 8d 77 48          	lea    r14,[rdi+0x48]
   1807e015a:	41 bc 38 00 00 00    	mov    r12d,0x38
   1807e0160:	41 bd 08 00 00 00    	mov    r13d,0x8
   1807e0166:	8b 48 44             	mov    ecx,DWORD PTR [rax+0x44]
   1807e0169:	89 8e c8 17 00 00    	mov    DWORD PTR [rsi+0x17c8],ecx
   1807e016f:	48 8b 05 8a 3c 04 03 	mov    rax,QWORD PTR [rip+0x3043c8a]        # 0x183823e00
   1807e0176:	44 8b 78 44          	mov    r15d,DWORD PTR [rax+0x44]
   1807e017a:	b8 10 00 00 00       	mov    eax,0x10
   1807e017f:	48 0f 44 e8          	cmove  rbp,rax
   1807e0183:	83 4d 00 01          	or     DWORD PTR [rbp+0x0],0x1
   1807e0187:	48 85 ff             	test   rdi,rdi
   1807e018a:	4d 0f 44 f4          	cmove  r14,r12
   1807e018e:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1807e0191:	48 85 c0             	test   rax,rax
   1807e0194:	75 27                	jne    0x1807e01bd
   1807e0196:	48 85 ff             	test   rdi,rdi
   1807e0199:	48 8d 5f 18          	lea    rbx,[rdi+0x18]
   1807e019d:	48 8b c3             	mov    rax,rbx
   1807e01a0:	49 0f 44 c5          	cmove  rax,r13
   1807e01a4:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807e01a7:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e01ab:	f6 00 01             	test   BYTE PTR [rax],0x1
   1807e01ae:	74 03                	je     0x1807e01b3
   1807e01b0:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e01b3:	e8 08 a4 97 00       	call   0x18115a5c0
   1807e01b8:	49 89 06             	mov    QWORD PTR [r14],rax
   1807e01bb:	eb 07                	jmp    0x1807e01c4
   1807e01bd:	48 8d 9e d8 17 00 00 	lea    rbx,[rsi+0x17d8]
   1807e01c4:	83 48 10 20          	or     DWORD PTR [rax+0x10],0x20
   1807e01c8:	0f 57 ff             	xorps  xmm7,xmm7
   1807e01cb:	44 89 78 54          	mov    DWORD PTR [rax+0x54],r15d
   1807e01cf:	f3 0f 10 b6 24 17 00 	movss  xmm6,DWORD PTR [rsi+0x1724]
   1807e01d6:	00 
   1807e01d7:	0f 2e f7             	ucomiss xmm6,xmm7
   1807e01da:	7a 44                	jp     0x1807e0220
   1807e01dc:	75 42                	jne    0x1807e0220
   1807e01de:	83 4d 00 01          	or     DWORD PTR [rbp+0x0],0x1
   1807e01e2:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1807e01e5:	48 85 c0             	test   rax,rax
   1807e01e8:	75 29                	jne    0x1807e0213
   1807e01ea:	48 85 ff             	test   rdi,rdi
   1807e01ed:	49 0f 44 dd          	cmove  rbx,r13
   1807e01f1:	48 8b 0b             	mov    rcx,QWORD PTR [rbx]
   1807e01f4:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e01f8:	f6 03 01             	test   BYTE PTR [rbx],0x1
   1807e01fb:	74 03                	je     0x1807e0200
   1807e01fd:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e0200:	e8 bb a3 97 00       	call   0x18115a5c0
   1807e0205:	48 85 ff             	test   rdi,rdi
   1807e0208:	48 8d 4f 48          	lea    rcx,[rdi+0x48]
   1807e020c:	49 0f 44 cc          	cmove  rcx,r12
   1807e0210:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807e0213:	45 33 ff             	xor    r15d,r15d
   1807e0216:	44 89 78 58          	mov    DWORD PTR [rax+0x58],r15d
   1807e021a:	83 60 10 bf          	and    DWORD PTR [rax+0x10],0xffffffbf
   1807e021e:	eb 41                	jmp    0x1807e0261
   1807e0220:	83 4d 00 01          	or     DWORD PTR [rbp+0x0],0x1
   1807e0224:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1807e0227:	48 85 c0             	test   rax,rax
   1807e022a:	75 29                	jne    0x1807e0255
   1807e022c:	48 85 ff             	test   rdi,rdi
   1807e022f:	49 0f 44 dd          	cmove  rbx,r13
   1807e0233:	48 8b 0b             	mov    rcx,QWORD PTR [rbx]
   1807e0236:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e023a:	f6 03 01             	test   BYTE PTR [rbx],0x1
   1807e023d:	74 03                	je     0x1807e0242
   1807e023f:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e0242:	e8 79 a3 97 00       	call   0x18115a5c0
   1807e0247:	48 85 ff             	test   rdi,rdi
   1807e024a:	48 8d 4f 48          	lea    rcx,[rdi+0x48]
   1807e024e:	49 0f 44 cc          	cmove  rcx,r12
   1807e0252:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807e0255:	83 48 10 40          	or     DWORD PTR [rax+0x10],0x40
   1807e0259:	45 33 ff             	xor    r15d,r15d
   1807e025c:	f3 0f 11 70 58       	movss  DWORD PTR [rax+0x58],xmm6
   1807e0261:	f3 0f 10 b6 28 17 00 	movss  xmm6,DWORD PTR [rsi+0x1728]
   1807e0268:	00 
   1807e0269:	48 8d 86 e0 17 00 00 	lea    rax,[rsi+0x17e0]
   1807e0270:	0f 2e f7             	ucomiss xmm6,xmm7
   1807e0273:	48 8d 8e 08 18 00 00 	lea    rcx,[rsi+0x1808]
   1807e027a:	7a 5a                	jp     0x1807e02d6
   1807e027c:	75 58                	jne    0x1807e02d6
   1807e027e:	48 85 ff             	test   rdi,rdi
   1807e0281:	bb 10 00 00 00       	mov    ebx,0x10
   1807e0286:	48 0f 44 c3          	cmove  rax,rbx
   1807e028a:	83 08 01             	or     DWORD PTR [rax],0x1
   1807e028d:	48 85 ff             	test   rdi,rdi
   1807e0290:	49 0f 44 cc          	cmove  rcx,r12
   1807e0294:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807e0297:	48 85 c0             	test   rax,rax
   1807e029a:	75 2d                	jne    0x1807e02c9
   1807e029c:	48 85 ff             	test   rdi,rdi
   1807e029f:	48 8d 47 18          	lea    rax,[rdi+0x18]
   1807e02a3:	49 0f 44 c5          	cmove  rax,r13
   1807e02a7:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807e02aa:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e02ae:	f6 00 01             	test   BYTE PTR [rax],0x1
   1807e02b1:	74 03                	je     0x1807e02b6
   1807e02b3:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e02b6:	e8 05 a3 97 00       	call   0x18115a5c0
   1807e02bb:	48 85 ff             	test   rdi,rdi
   1807e02be:	48 8d 4f 48          	lea    rcx,[rdi+0x48]
   1807e02c2:	49 0f 44 cc          	cmove  rcx,r12
   1807e02c6:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807e02c9:	44 89 78 5c          	mov    DWORD PTR [rax+0x5c],r15d
   1807e02cd:	81 60 10 7f ff ff ff 	and    DWORD PTR [rax+0x10],0xffffff7f
   1807e02d4:	eb 57                	jmp    0x1807e032d
   1807e02d6:	48 85 ff             	test   rdi,rdi
   1807e02d9:	bb 10 00 00 00       	mov    ebx,0x10
   1807e02de:	48 0f 44 c3          	cmove  rax,rbx
   1807e02e2:	83 08 01             	or     DWORD PTR [rax],0x1
   1807e02e5:	48 85 ff             	test   rdi,rdi
   1807e02e8:	49 0f 44 cc          	cmove  rcx,r12
   1807e02ec:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807e02ef:	48 85 c0             	test   rax,rax
   1807e02f2:	75 2d                	jne    0x1807e0321
   1807e02f4:	48 85 ff             	test   rdi,rdi
   1807e02f7:	48 8d 47 18          	lea    rax,[rdi+0x18]
   1807e02fb:	49 0f 44 c5          	cmove  rax,r13
   1807e02ff:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807e0302:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e0306:	f6 00 01             	test   BYTE PTR [rax],0x1
   1807e0309:	74 03                	je     0x1807e030e
   1807e030b:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e030e:	e8 ad a2 97 00       	call   0x18115a5c0
   1807e0313:	48 85 ff             	test   rdi,rdi
   1807e0316:	48 8d 4f 48          	lea    rcx,[rdi+0x48]
   1807e031a:	49 0f 44 cc          	cmove  rcx,r12
   1807e031e:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807e0321:	81 48 10 80 00 00 00 	or     DWORD PTR [rax+0x10],0x80
   1807e0328:	f3 0f 11 70 5c       	movss  DWORD PTR [rax+0x5c],xmm6
   1807e032d:	f3 0f 10 b6 2c 17 00 	movss  xmm6,DWORD PTR [rsi+0x172c]
   1807e0334:	00 
   1807e0335:	48 8d 86 e0 17 00 00 	lea    rax,[rsi+0x17e0]
   1807e033c:	0f 2e f7             	ucomiss xmm6,xmm7
   1807e033f:	48 8d 8e 08 18 00 00 	lea    rcx,[rsi+0x1808]
   1807e0346:	7a 55                	jp     0x1807e039d
   1807e0348:	75 53                	jne    0x1807e039d
   1807e034a:	48 85 ff             	test   rdi,rdi
   1807e034d:	48 0f 44 c3          	cmove  rax,rbx
   1807e0351:	83 08 01             	or     DWORD PTR [rax],0x1
   1807e0354:	48 85 ff             	test   rdi,rdi
   1807e0357:	49 0f 44 cc          	cmove  rcx,r12
   1807e035b:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807e035e:	48 85 c0             	test   rax,rax
   1807e0361:	75 2d                	jne    0x1807e0390
   1807e0363:	48 85 ff             	test   rdi,rdi
   1807e0366:	48 8d 47 18          	lea    rax,[rdi+0x18]
   1807e036a:	49 0f 44 c5          	cmove  rax,r13
   1807e036e:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807e0371:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e0375:	f6 00 01             	test   BYTE PTR [rax],0x1
   1807e0378:	74 03                	je     0x1807e037d
   1807e037a:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e037d:	e8 3e a2 97 00       	call   0x18115a5c0
   1807e0382:	48 85 ff             	test   rdi,rdi
   1807e0385:	48 8d 4f 48          	lea    rcx,[rdi+0x48]
   1807e0389:	49 0f 44 cc          	cmove  rcx,r12
   1807e038d:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807e0390:	44 89 78 60          	mov    DWORD PTR [rax+0x60],r15d
   1807e0394:	81 60 10 ff fe ff ff 	and    DWORD PTR [rax+0x10],0xfffffeff
   1807e039b:	eb 52                	jmp    0x1807e03ef
   1807e039d:	48 85 ff             	test   rdi,rdi
   1807e03a0:	48 0f 44 c3          	cmove  rax,rbx
   1807e03a4:	83 08 01             	or     DWORD PTR [rax],0x1
   1807e03a7:	48 85 ff             	test   rdi,rdi
   1807e03aa:	49 0f 44 cc          	cmove  rcx,r12
   1807e03ae:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1807e03b1:	48 85 c0             	test   rax,rax
   1807e03b4:	75 2d                	jne    0x1807e03e3
   1807e03b6:	48 85 ff             	test   rdi,rdi
   1807e03b9:	48 8d 47 18          	lea    rax,[rdi+0x18]
   1807e03bd:	49 0f 44 c5          	cmove  rax,r13
   1807e03c1:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807e03c4:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e03c8:	f6 00 01             	test   BYTE PTR [rax],0x1
   1807e03cb:	74 03                	je     0x1807e03d0
   1807e03cd:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e03d0:	e8 eb a1 97 00       	call   0x18115a5c0
   1807e03d5:	48 85 ff             	test   rdi,rdi
   1807e03d8:	48 8d 4f 48          	lea    rcx,[rdi+0x48]
   1807e03dc:	49 0f 44 cc          	cmove  rcx,r12
   1807e03e0:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807e03e3:	81 48 10 00 01 00 00 	or     DWORD PTR [rax+0x10],0x100
   1807e03ea:	f3 0f 11 70 60       	movss  DWORD PTR [rax+0x60],xmm6
   1807e03ef:	48 8b 96 30 17 00 00 	mov    rdx,QWORD PTR [rsi+0x1730]
   1807e03f6:	48 8d 8e 30 18 00 00 	lea    rcx,[rsi+0x1830]
   1807e03fd:	41 b8 01 00 00 00    	mov    r8d,0x1
   1807e0403:	e8 48 2a 92 00       	call   0x181102e50
   1807e0408:	48 8b 96 38 17 00 00 	mov    rdx,QWORD PTR [rsi+0x1738]
   1807e040f:	48 8d 8e 30 18 00 00 	lea    rcx,[rsi+0x1830]
   1807e0416:	41 b8 04 00 00 00    	mov    r8d,0x4
   1807e041c:	e8 2f 2a 92 00       	call   0x181102e50
   1807e0421:	48 8d 15 c8 88 1e 02 	lea    rdx,[rip+0x21e88c8]        # 0x1829c8cf0
   1807e0428:	48 8d 8e a8 17 00 00 	lea    rcx,[rsi+0x17a8]
   1807e042f:	48 8d 9e e0 17 00 00 	lea    rbx,[rsi+0x17e0]
   1807e0436:	4c 8d b6 08 18 00 00 	lea    r14,[rsi+0x1808]
   1807e043d:	e8 ae 1a a7 ff       	call   0x180251ef0
   1807e0442:	0f 28 74 24 40       	movaps xmm6,XMMWORD PTR [rsp+0x40]
   1807e0447:	84 c0                	test   al,al
   1807e0449:	b8 10 00 00 00       	mov    eax,0x10
   1807e044e:	0f 84 e6 00 00 00    	je     0x1807e053a

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807e0454 <.text+0x7df454>:
   1807e0454:	48 85 ff             	test   rdi,rdi
   1807e0457:	48 0f 44 d8          	cmove  rbx,rax
   1807e045b:	83 0b 01             	or     DWORD PTR [rbx],0x1
   1807e045e:	48 85 ff             	test   rdi,rdi
   1807e0461:	4d 0f 44 f4          	cmove  r14,r12
   1807e0465:	49 8b 1e             	mov    rbx,QWORD PTR [r14]
   1807e0468:	48 85 db             	test   rbx,rbx
   1807e046b:	75 30                	jne    0x1807e049d
   1807e046d:	48 85 ff             	test   rdi,rdi
   1807e0470:	48 8d 47 18          	lea    rax,[rdi+0x18]
   1807e0474:	49 0f 44 c5          	cmove  rax,r13
   1807e0478:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807e047b:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e047f:	f6 00 01             	test   BYTE PTR [rax],0x1
   1807e0482:	74 03                	je     0x1807e0487
   1807e0484:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e0487:	e8 34 a1 97 00       	call   0x18115a5c0
   1807e048c:	48 85 ff             	test   rdi,rdi
   1807e048f:	48 8d 4f 48          	lea    rcx,[rdi+0x48]
   1807e0493:	48 8b d8             	mov    rbx,rax
   1807e0496:	49 0f 44 cc          	cmove  rcx,r12
   1807e049a:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807e049d:	83 4b 10 04          	or     DWORD PTR [rbx+0x10],0x4
   1807e04a1:	48 8b 43 40          	mov    rax,QWORD PTR [rbx+0x40]
   1807e04a5:	48 85 c0             	test   rax,rax
   1807e04a8:	75 1a                	jne    0x1807e04c4
   1807e04aa:	48 8b 4b 08          	mov    rcx,QWORD PTR [rbx+0x8]
   1807e04ae:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e04b2:	f6 43 08 01          	test   BYTE PTR [rbx+0x8],0x1
   1807e04b6:	74 03                	je     0x1807e04bb
   1807e04b8:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e04bb:	e8 60 60 2e 01       	call   0x181ac6520
   1807e04c0:	48 89 43 40          	mov    QWORD PTR [rbx+0x40],rax
   1807e04c4:	f3 0f 10 86 a8 17 00 	movss  xmm0,DWORD PTR [rsi+0x17a8]
   1807e04cb:	00 
   1807e04cc:	0f 2e c7             	ucomiss xmm0,xmm7
   1807e04cf:	7a 0f                	jp     0x1807e04e0
   1807e04d1:	75 0d                	jne    0x1807e04e0
   1807e04d3:	44 89 78 18          	mov    DWORD PTR [rax+0x18],r15d
   1807e04d7:	83 60 10 fe          	and    DWORD PTR [rax+0x10],0xfffffffe
   1807e04db:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
   1807e04de:	eb 0c                	jmp    0x1807e04ec
   1807e04e0:	83 48 10 01          	or     DWORD PTR [rax+0x10],0x1
   1807e04e4:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
   1807e04e7:	f3 0f 11 40 18       	movss  DWORD PTR [rax+0x18],xmm0
   1807e04ec:	f3 0f 10 86 ac 17 00 	movss  xmm0,DWORD PTR [rsi+0x17ac]
   1807e04f3:	00 
   1807e04f4:	0f 2e c7             	ucomiss xmm0,xmm7
   1807e04f7:	7a 0e                	jp     0x1807e0507
   1807e04f9:	75 0c                	jne    0x1807e0507
   1807e04fb:	83 e1 fd             	and    ecx,0xfffffffd
   1807e04fe:	44 89 78 1c          	mov    DWORD PTR [rax+0x1c],r15d
   1807e0502:	89 48 10             	mov    DWORD PTR [rax+0x10],ecx
   1807e0505:	eb 0b                	jmp    0x1807e0512
   1807e0507:	83 c9 02             	or     ecx,0x2
   1807e050a:	89 48 10             	mov    DWORD PTR [rax+0x10],ecx
   1807e050d:	f3 0f 11 40 1c       	movss  DWORD PTR [rax+0x1c],xmm0
   1807e0512:	f3 0f 10 86 b0 17 00 	movss  xmm0,DWORD PTR [rsi+0x17b0]
   1807e0519:	00 
   1807e051a:	0f 2e c7             	ucomiss xmm0,xmm7
   1807e051d:	7a 0e                	jp     0x1807e052d
   1807e051f:	75 0c                	jne    0x1807e052d
   1807e0521:	83 e1 fb             	and    ecx,0xfffffffb
   1807e0524:	44 89 78 20          	mov    DWORD PTR [rax+0x20],r15d
   1807e0528:	89 48 10             	mov    DWORD PTR [rax+0x10],ecx
   1807e052b:	eb 5b                	jmp    0x1807e0588
   1807e052d:	83 c9 04             	or     ecx,0x4
   1807e0530:	89 48 10             	mov    DWORD PTR [rax+0x10],ecx
   1807e0533:	f3 0f 11 40 20       	movss  DWORD PTR [rax+0x20],xmm0
   1807e0538:	eb 4e                	jmp    0x1807e0588
   1807e053a:	48 85 ff             	test   rdi,rdi
   1807e053d:	48 0f 44 d8          	cmove  rbx,rax
   1807e0541:	83 0b 01             	or     DWORD PTR [rbx],0x1
   1807e0544:	48 85 ff             	test   rdi,rdi
   1807e0547:	4d 0f 44 f4          	cmove  r14,r12
   1807e054b:	49 8b 0e             	mov    rcx,QWORD PTR [r14]
   1807e054e:	48 85 c9             	test   rcx,rcx
   1807e0551:	75 30                	jne    0x1807e0583
   1807e0553:	48 85 ff             	test   rdi,rdi
   1807e0556:	48 8d 47 18          	lea    rax,[rdi+0x18]
   1807e055a:	49 0f 44 c5          	cmove  rax,r13
   1807e055e:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807e0561:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e0565:	f6 00 01             	test   BYTE PTR [rax],0x1
   1807e0568:	74 03                	je     0x1807e056d
   1807e056a:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e056d:	e8 4e a0 97 00       	call   0x18115a5c0
   1807e0572:	48 8b c8             	mov    rcx,rax
   1807e0575:	48 85 ff             	test   rdi,rdi
   1807e0578:	48 8d 47 48          	lea    rax,[rdi+0x48]
   1807e057c:	49 0f 44 c4          	cmove  rax,r12
   1807e0580:	48 89 08             	mov    QWORD PTR [rax],rcx
   1807e0583:	e8 08 ed 97 00       	call   0x18115f290
   1807e0588:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1807e058b:	48 8d 54 24 20       	lea    rdx,[rsp+0x20]
   1807e0590:	48 8b ce             	mov    rcx,rsi
   1807e0593:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1807e0599:	48 8b d0             	mov    rdx,rax
   1807e059c:	48 8b cf             	mov    rcx,rdi
   1807e059f:	e8 fc b6 07 00       	call   0x18085bca0
   1807e05a4:	0f 28 7c 24 30       	movaps xmm7,XMMWORD PTR [rsp+0x30]
   1807e05a9:	4c 8b 7c 24 50       	mov    r15,QWORD PTR [rsp+0x50]
   1807e05ae:	4c 8b 74 24 58       	mov    r14,QWORD PTR [rsp+0x58]
   1807e05b3:	4c 8b 6c 24 60       	mov    r13,QWORD PTR [rsp+0x60]
   1807e05b8:	4c 8b 64 24 68       	mov    r12,QWORD PTR [rsp+0x68]
   1807e05bd:	48 8b bc 24 98 00 00 	mov    rdi,QWORD PTR [rsp+0x98]
   1807e05c4:	00 
   1807e05c5:	48 8b ac 24 90 00 00 	mov    rbp,QWORD PTR [rsp+0x90]
   1807e05cc:	00 
   1807e05cd:	48 8b 9c 24 88 00 00 	mov    rbx,QWORD PTR [rsp+0x88]
   1807e05d4:	00 

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807e05d5 <.text+0x7df5d5>:
   1807e05d5:	48 83 c4 70          	add    rsp,0x70
   1807e05d9:	5e                   	pop    rsi
   1807e05da:	c3                   	ret


bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180609ff0 <.text+0x608ff0>:
   180609ff0:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   180609ff5:	55                   	push   rbp
   180609ff6:	56                   	push   rsi
   180609ff7:	57                   	push   rdi
   180609ff8:	41 56                	push   r14
   180609ffa:	41 57                	push   r15
   180609ffc:	48 8d 6c 24 c9       	lea    rbp,[rsp-0x37]
   18060a001:	48 81 ec d0 00 00 00 	sub    rsp,0xd0
   18060a008:	48 8b f9             	mov    rdi,rcx
   18060a00b:	0f 31                	rdtsc
   18060a00d:	f3 0f 10 0d f7 d3 3c 	movss  xmm1,DWORD PTR [rip+0x23cd3f7]        # 0x1829d740c
   18060a014:	02 
   18060a015:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   18060a019:	48 c1 e2 20          	shl    rdx,0x20
   18060a01d:	48 0b c2             	or     rax,rdx
   18060a020:	4c 8b f8             	mov    r15,rax
   18060a023:	e8 e8 57 c4 ff       	call   0x18024f810
   18060a028:	45 33 c0             	xor    r8d,r8d
   18060a02b:	48 8b cf             	mov    rcx,rdi
   18060a02e:	8b 10                	mov    edx,DWORD PTR [rax]
   18060a030:	e8 5b 78 82 00       	call   0x180e31890
   18060a035:	48 8b 17             	mov    rdx,QWORD PTR [rdi]
   18060a038:	48 8b cf             	mov    rcx,rdi
   18060a03b:	ff 92 e0 0c 00 00    	call   QWORD PTR [rdx+0xce0]
   18060a041:	33 f6                	xor    esi,esi
   18060a043:	48 89 7d f7          	mov    QWORD PTR [rbp-0x9],rdi
   18060a047:	48 8d 0d 42 07 5c 03 	lea    rcx,[rip+0x35c0742]        # 0x183bca790
   18060a04e:	48 89 75 ff          	mov    QWORD PTR [rbp-0x1],rsi
   18060a052:	48 89 75 07          	mov    QWORD PTR [rbp+0x7],rsi
   18060a056:	e8 b5 18 c6 ff       	call   0x18026b910
   18060a05b:	0f 57 c9             	xorps  xmm1,xmm1
   18060a05e:	f3 0f 11 45 0f       	movss  DWORD PTR [rbp+0xf],xmm0
   18060a063:	0f 2f c1             	comiss xmm0,xmm1
   18060a066:	76 0d                	jbe    0x18060a075
   18060a068:	0f 31                	rdtsc
   18060a06a:	48 c1 e2 20          	shl    rdx,0x20
   18060a06e:	48 0b c2             	or     rax,rdx
   18060a071:	48 89 45 ff          	mov    QWORD PTR [rbp-0x1],rax
   18060a075:	48 8d 05 54 a2 4f 02 	lea    rax,[rip+0x24fa254]        # 0x182b042d0
   18060a07c:	48 c7 45 8f da 08 00 	mov    QWORD PTR [rbp-0x71],0x8da
   18060a083:	00 
   18060a084:	48 89 45 87          	mov    QWORD PTR [rbp-0x79],rax
   18060a088:	4c 8d 45 17          	lea    r8,[rbp+0x17]
   18060a08c:	0f 10 45 87          	movups xmm0,XMMWORD PTR [rbp-0x79]
   18060a090:	48 8d 05 49 a3 4f 02 	lea    rax,[rip+0x24fa349]        # 0x182b043e0
   18060a097:	48 89 45 97          	mov    QWORD PTR [rbp-0x69],rax
   18060a09b:	48 8d 15 2e 4d 0e 03 	lea    rdx,[rip+0x30e4d2e]        # 0x1836eedd0
   18060a0a2:	f2 0f 10 4d 97       	movsd  xmm1,QWORD PTR [rbp-0x69]
   18060a0a7:	48 8d 0d 42 a3 4f 02 	lea    rcx,[rip+0x24fa342]        # 0x182b043f0
   18060a0ae:	f2 0f 11 4d 27       	movsd  QWORD PTR [rbp+0x27],xmm1
   18060a0b3:	0f 29 45 17          	movaps XMMWORD PTR [rbp+0x17],xmm0
   18060a0b7:	ff 15 53 91 39 02    	call   QWORD PTR [rip+0x2399153]        # 0x1829a3210
   18060a0bd:	48 8d 8f 10 06 00 00 	lea    rcx,[rdi+0x610]
   18060a0c4:	48 8b d8             	mov    rbx,rax
   18060a0c7:	e8 e4 6c 79 01       	call   0x181da0db0
   18060a0cc:	0f b6 4d e0          	movzx  ecx,BYTE PTR [rbp-0x20]
   18060a0d0:	0f 57 c0             	xorps  xmm0,xmm0
   18060a0d3:	80 e1 c9             	and    cl,0xc9
   18060a0d6:	88 45 df             	mov    BYTE PTR [rbp-0x21],al
   18060a0d9:	48 8b 87 f0 10 00 00 	mov    rax,QWORD PTR [rdi+0x10f0]
   18060a0e0:	80 c9 49             	or     cl,0x49
   18060a0e3:	88 4d e0             	mov    BYTE PTR [rbp-0x20],cl
   18060a0e6:	41 be ff ff ff ff    	mov    r14d,0xffffffff
   18060a0ec:	48 8d 0d 8d f3 3b 02 	lea    rcx,[rip+0x23bf38d]        # 0x1829c9480
   18060a0f3:	66 0f 7f 45 b7       	movdqa XMMWORD PTR [rbp-0x49],xmm0
   18060a0f8:	48 89 4d a7          	mov    QWORD PTR [rbp-0x59],rcx
   18060a0fc:	48 0f ba e8 13       	bts    rax,0x13
   18060a101:	48 8b cf             	mov    rcx,rdi
   18060a104:	44 89 75 cb          	mov    DWORD PTR [rbp-0x35],r14d
   18060a108:	44 89 75 d3          	mov    DWORD PTR [rbp-0x2d],r14d
   18060a10c:	c7 45 d9 00 00 ff ff 	mov    DWORD PTR [rbp-0x27],0xffff0000
   18060a113:	66 c7 45 dd 00 0f    	mov    WORD PTR [rbp-0x23],0xf00
   18060a119:	40 88 75 e7          	mov    BYTE PTR [rbp-0x19],sil
   18060a11d:	48 89 45 af          	mov    QWORD PTR [rbp-0x51],rax
   18060a121:	e8 4a 7e 64 01       	call   0x181c51f70
   18060a126:	48 8b cf             	mov    rcx,rdi
   18060a129:	89 45 c7             	mov    DWORD PTR [rbp-0x39],eax
   18060a12c:	e8 9f 43 65 01       	call   0x181c5e4d0
   18060a131:	66 89 45 d7          	mov    WORD PTR [rbp-0x29],ax
   18060a135:	48 8b cf             	mov    rcx,rdi
   18060a138:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   18060a13b:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   18060a141:	48 85 c0             	test   rax,rax
   18060a144:	74 12                	je     0x18060a158
   18060a146:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   18060a149:	48 8b cf             	mov    rcx,rdi
   18060a14c:	ff 90 28 02 00 00    	call   QWORD PTR [rax+0x228]
   18060a152:	f6 40 5a 04          	test   BYTE PTR [rax+0x5a],0x4
   18060a156:	75 60                	jne    0x18060a1b8
   18060a158:	8b 8f ec 03 00 00    	mov    ecx,DWORD PTR [rdi+0x3ec]
   18060a15e:	41 3b ce             	cmp    ecx,r14d
   18060a161:	74 4a                	je     0x18060a1ad
   18060a163:	4c 8b 05 e6 1d 3c 03 	mov    r8,QWORD PTR [rip+0x33c1de6]        # 0x1839cbf50
   18060a16a:	4d 85 c0             	test   r8,r8
   18060a16d:	74 3e                	je     0x18060a1ad
   18060a16f:	83 f9 fe             	cmp    ecx,0xfffffffe
   18060a172:	74 2e                	je     0x18060a1a2
   18060a174:	8b c1                	mov    eax,ecx
   18060a176:	25 ff 7f 00 00       	and    eax,0x7fff
   18060a17b:	8b d0                	mov    edx,eax
   18060a17d:	48 c1 e8 09          	shr    rax,0x9
   18060a181:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   18060a185:	4d 85 c9             	test   r9,r9
   18060a188:	74 18                	je     0x18060a1a2
   18060a18a:	81 e2 ff 01 00 00    	and    edx,0x1ff
   18060a190:	48 6b c2 70          	imul   rax,rdx,0x70
   18060a194:	49 03 c1             	add    rax,r9
   18060a197:	74 09                	je     0x18060a1a2
   18060a199:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   18060a19c:	48 0f 45 c6          	cmovne rax,rsi
   18060a1a0:	eb 03                	jmp    0x18060a1a5
   18060a1a2:	48 8b c6             	mov    rax,rsi
   18060a1a5:	48 85 c0             	test   rax,rax
   18060a1a8:	74 03                	je     0x18060a1ad
   18060a1aa:	48 8b 30             	mov    rsi,QWORD PTR [rax]
   18060a1ad:	48 8b ce             	mov    rcx,rsi
   18060a1b0:	e8 bb 7d 64 01       	call   0x181c51f70
   18060a1b5:	44 8b f0             	mov    r14d,eax
   18060a1b8:	48 8d 4d af          	lea    rcx,[rbp-0x51]
   18060a1bc:	44 89 75 cf          	mov    DWORD PTR [rbp-0x31],r14d
   18060a1c0:	e8 fb 3d 7b 01       	call   0x181dbdfc0
   18060a1c5:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   18060a1c9:	e8 f2 9e 78 01       	call   0x181d940c0
   18060a1ce:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   18060a1d1:	48 8b cf             	mov    rcx,rdi
   18060a1d4:	ff 90 c0 0b 00 00    	call   QWORD PTR [rax+0xbc0]
   18060a1da:	0f b6 d0             	movzx  edx,al
   18060a1dd:	48 8b cf             	mov    rcx,rdi
   18060a1e0:	0f b6 f0             	movzx  esi,al
   18060a1e3:	e8 e8 dd 8d 01       	call   0x181ee7fd0
   18060a1e8:	40 84 f6             	test   sil,sil
   18060a1eb:	75 31                	jne    0x18060a21e
   18060a1ed:	48 8b cf             	mov    rcx,rdi
   18060a1f0:	e8 7b 71 00 00       	call   0x180611370
   18060a1f5:	48 8b 17             	mov    rdx,QWORD PTR [rdi]
   18060a1f8:	48 8b cf             	mov    rcx,rdi
   18060a1fb:	40 88 35 de 4c 5c 03 	mov    BYTE PTR [rip+0x35c4cde],sil        # 0x183bceee0
   18060a202:	ff 92 98 0b 00 00    	call   QWORD PTR [rdx+0xb98]
   18060a208:	48 8b 0d f1 9b 21 03 	mov    rcx,QWORD PTR [rip+0x3219bf1]        # 0x183823e00
   18060a20f:	f3 0f 10 49 30       	movss  xmm1,DWORD PTR [rcx+0x30]
   18060a214:	48 8b cf             	mov    rcx,rdi
   18060a217:	e8 14 79 82 00       	call   0x180e31b30
   18060a21c:	eb 1d                	jmp    0x18060a23b
   18060a21e:	f3 0f 10 0d d2 d1 3c 	movss  xmm1,DWORD PTR [rip+0x23cd1d2]        # 0x1829d73f8
   18060a225:	02 
   18060a226:	48 8d 4d 6f          	lea    rcx,[rbp+0x6f]
   18060a22a:	e8 e1 55 c4 ff       	call   0x18024f810
   18060a22f:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   18060a233:	f3 0f 11 87 00 0f 00 	movss  DWORD PTR [rdi+0xf00],xmm0
   18060a23a:	00 
   18060a23b:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   18060a23e:	40 0f b6 d6          	movzx  edx,sil
   18060a242:	48 8b cf             	mov    rcx,rdi
   18060a245:	ff 90 c8 0b 00 00    	call   QWORD PTR [rax+0xbc8]
   18060a24b:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   18060a24f:	e8 8c a2 78 01       	call   0x181d944e0
   18060a254:	ff d3                	call   rbx
   18060a256:	48 8d 4d f7          	lea    rcx,[rbp-0x9]
   18060a25a:	e8 f1 d5 fc ff       	call   0x1805d7850
   18060a25f:	0f 31                	rdtsc
   18060a261:	48 c1 e2 20          	shl    rdx,0x20
   18060a265:	48 0b c2             	or     rax,rdx
   18060a268:	48 8b d8             	mov    rbx,rax
   18060a26b:	ff 15 3f 91 39 02    	call   QWORD PTR [rip+0x239913f]        # 0x1829a33b0
   18060a271:	48 8b c8             	mov    rcx,rax
   18060a274:	0f 57 c0             	xorps  xmm0,xmm0
   18060a277:	48 85 c0             	test   rax,rax
   18060a27a:	78 07                	js     0x18060a283
   18060a27c:	f2 48 0f 2a c0       	cvtsi2sd xmm0,rax
   18060a281:	eb 12                	jmp    0x18060a295
   18060a283:	48 d1 e8             	shr    rax,1
   18060a286:	83 e1 01             	and    ecx,0x1
   18060a289:	48 0b c1             	or     rax,rcx
   18060a28c:	f2 48 0f 2a c0       	cvtsi2sd xmm0,rax
   18060a291:	f2 0f 58 c0          	addsd  xmm0,xmm0
   18060a295:	49 2b df             	sub    rbx,r15
   18060a298:	f2 0f 10 0d d8 d0 3c 	movsd  xmm1,QWORD PTR [rip+0x23cd0d8]        # 0x1829d7378
   18060a29f:	02 
   18060a2a0:	f2 0f 5e c8          	divsd  xmm1,xmm0
   18060a2a4:	0f 57 c0             	xorps  xmm0,xmm0
   18060a2a7:	78 07                	js     0x18060a2b0
   18060a2a9:	f2 48 0f 2a c3       	cvtsi2sd xmm0,rbx
   18060a2ae:	eb 15                	jmp    0x18060a2c5
   18060a2b0:	48 8b c3             	mov    rax,rbx
   18060a2b3:	83 e3 01             	and    ebx,0x1
   18060a2b6:	48 d1 e8             	shr    rax,1
   18060a2b9:	48 0b c3             	or     rax,rbx
   18060a2bc:	f2 48 0f 2a c0       	cvtsi2sd xmm0,rax
   18060a2c1:	f2 0f 58 c0          	addsd  xmm0,xmm0
   18060a2c5:	48 8b 9c 24 10 01 00 	mov    rbx,QWORD PTR [rsp+0x110]
   18060a2cc:	00 
   18060a2cd:	f2 0f 59 c8          	mulsd  xmm1,xmm0
   18060a2d1:	66 0f 5a c1          	cvtpd2ps xmm0,xmm1
   18060a2d5:	f3 0f 11 87 00 11 00 	movss  DWORD PTR [rdi+0x1100],xmm0
   18060a2dc:	00 
   18060a2dd:	f3 0f 10 0d 47 4a 0e 	movss  xmm1,DWORD PTR [rip+0x30e4a47]        # 0x1836eed2c
   18060a2e4:	03 
   18060a2e5:	ff 05 45 4a 0e 03    	inc    DWORD PTR [rip+0x30e4a45]        # 0x1836eed30
   18060a2eb:	f3 0f 58 c8          	addss  xmm1,xmm0
   18060a2ef:	f3 0f 11 0d 35 4a 0e 	movss  DWORD PTR [rip+0x30e4a35],xmm1        # 0x1836eed2c
   18060a2f6:	03 
   18060a2f7:	48 81 c4 d0 00 00 00 	add    rsp,0xd0
   18060a2fe:	41 5f                	pop    r15
   18060a300:	41 5e                	pop    r14
   18060a302:	5f                   	pop    rdi
   18060a303:	5e                   	pop    rsi
   18060a304:	5d                   	pop    rbp
   18060a305:	c3                   	ret

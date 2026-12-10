
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180830430 <.text+0x82f430>:
   180830430:	40 55                	rex push rbp
   180830432:	53                   	push   rbx
   180830433:	56                   	push   rsi
   180830434:	57                   	push   rdi
   180830435:	41 54                	push   r12
   180830437:	48 8d 6c 24 90       	lea    rbp,[rsp-0x70]
   18083043c:	48 81 ec 70 01 00 00 	sub    rsp,0x170
   180830443:	48 8d 95 a8 00 00 00 	lea    rdx,[rbp+0xa8]
   18083044a:	48 8b f1             	mov    rsi,rcx
   18083044d:	e8 2e c1 ca 01       	call   0x1824dc580
   180830452:	48 8b 05 a7 39 ff 02 	mov    rax,QWORD PTR [rip+0x2ff39a7]        # 0x183823e00
   180830459:	4c 8b 05 b0 23 43 03 	mov    r8,QWORD PTR [rip+0x34323b0]        # 0x183c62810
   180830460:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
   180830463:	03 85 a8 00 00 00    	add    eax,DWORD PTR [rbp+0xa8]
   180830469:	99                   	cdq
   18083046a:	41 f7 78 58          	idiv   DWORD PTR [r8+0x58]
   18083046e:	85 d2                	test   edx,edx
   180830470:	0f 85 1e 06 00 00    	jne    0x180830a94
   180830476:	48 8b 56 10          	mov    rdx,QWORD PTR [rsi+0x10]
   18083047a:	48 8d 8d a8 00 00 00 	lea    rcx,[rbp+0xa8]
   180830481:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180830484:	e8 97 de 1d 00       	call   0x180a0e320
   180830489:	48 8d 96 80 18 00 00 	lea    rdx,[rsi+0x1880]
   180830490:	48 8d 8d a8 00 00 00 	lea    rcx,[rbp+0xa8]
   180830497:	e8 d4 1b a2 ff       	call   0x180252070
   18083049c:	48 8b 86 20 03 00 00 	mov    rax,QWORD PTR [rsi+0x320]
   1808304a3:	f3 0f 10 88 b4 0c 00 	movss  xmm1,DWORD PTR [rax+0xcb4]
   1808304aa:	00 
   1808304ab:	0f 2f c8             	comiss xmm1,xmm0
   1808304ae:	0f 87 e0 05 00 00    	ja     0x180830a94
   1808304b4:	48 8b 9e 68 18 00 00 	mov    rbx,QWORD PTR [rsi+0x1868]
   1808304bb:	4c 8d a6 68 18 00 00 	lea    r12,[rsi+0x1868]
   1808304c2:	48 81 c3 e0 10 00 00 	add    rbx,0x10e0
   1808304c9:	74 28                	je     0x1808304f3
   1808304cb:	48 8b cb             	mov    rcx,rbx
   1808304ce:	e8 0d 72 d2 ff       	call   0x1805576e0
   1808304d3:	84 c0                	test   al,al
   1808304d5:	0f 85 b9 05 00 00    	jne    0x180830a94
   1808304db:	48 8b cb             	mov    rcx,rbx
   1808304de:	e8 0d 57 d1 ff       	call   0x180545bf0
   1808304e3:	48 85 c0             	test   rax,rax
   1808304e6:	0f 85 a8 05 00 00    	jne    0x180830a94
   1808304ec:	4c 8d a6 68 18 00 00 	lea    r12,[rsi+0x1868]
   1808304f3:	48 8b 8e 68 18 00 00 	mov    rcx,QWORD PTR [rsi+0x1868]
   1808304fa:	e8 01 8c 41 00       	call   0x180c49100
   1808304ff:	48 85 c0             	test   rax,rax
   180830502:	0f 84 8c 05 00 00    	je     0x180830a94

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180830508 <.text+0x82f508>:
   180830508:	4c 89 b4 24 b0 01 00 	mov    QWORD PTR [rsp+0x1b0],r14
   18083050f:	00 
   180830510:	48 8b c8             	mov    rcx,rax
   180830513:	4c 89 bc 24 b8 01 00 	mov    QWORD PTR [rsp+0x1b8],r15
   18083051a:	00 
   18083051b:	45 33 f6             	xor    r14d,r14d
   18083051e:	0f 29 b4 24 60 01 00 	movaps XMMWORD PTR [rsp+0x160],xmm6
   180830525:	00 
   180830526:	4c 89 ac 24 a0 01 00 	mov    QWORD PTR [rsp+0x1a0],r13
   18083052d:	00 
   18083052e:	0f 29 bc 24 50 01 00 	movaps XMMWORD PTR [rsp+0x150],xmm7
   180830535:	00 
   180830536:	44 0f 29 84 24 40 01 	movaps XMMWORD PTR [rsp+0x140],xmm8
   18083053d:	00 00 
   18083053f:	44 0f 29 8c 24 30 01 	movaps XMMWORD PTR [rsp+0x130],xmm9
   180830546:	00 00 
   180830548:	44 0f 29 94 24 20 01 	movaps XMMWORD PTR [rsp+0x120],xmm10
   18083054f:	00 00 
   180830551:	44 0f 29 9c 24 10 01 	movaps XMMWORD PTR [rsp+0x110],xmm11
   180830558:	00 00 
   18083055a:	44 0f 29 a4 24 00 01 	movaps XMMWORD PTR [rsp+0x100],xmm12
   180830561:	00 00 
   180830563:	44 0f 29 ac 24 f0 00 	movaps XMMWORD PTR [rsp+0xf0],xmm13
   18083056a:	00 00 
   18083056c:	4c 89 75 b8          	mov    QWORD PTR [rbp-0x48],r14
   180830570:	4c 89 75 c0          	mov    QWORD PTR [rbp-0x40],r14
   180830574:	44 89 75 b0          	mov    DWORD PTR [rbp-0x50],r14d
   180830578:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   18083057b:	44 0f 29 b4 24 e0 00 	movaps XMMWORD PTR [rsp+0xe0],xmm14
   180830582:	00 00 
   180830584:	44 0f 29 bc 24 d0 00 	movaps XMMWORD PTR [rsp+0xd0],xmm15
   18083058b:	00 00 
   18083058d:	ff 92 e8 0b 00 00    	call   QWORD PTR [rdx+0xbe8]
   180830593:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   180830596:	48 8d 55 90          	lea    rdx,[rbp-0x70]
   18083059a:	48 8b 9e 68 18 00 00 	mov    rbx,QWORD PTR [rsi+0x1868]
   1808305a1:	48 8b ce             	mov    rcx,rsi
   1808305a4:	0f 28 f0             	movaps xmm6,xmm0
   1808305a7:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1808305ad:	f3 0f 59 35 a7 6d 1a 	mulss  xmm6,DWORD PTR [rip+0x21a6da7]        # 0x1829d735c
   1808305b4:	02 
   1808305b5:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
   1808305b9:	0f b6 8e 48 03 00 00 	movzx  ecx,BYTE PTR [rsi+0x348]
   1808305c0:	4c 8b cb             	mov    r9,rbx
   1808305c3:	c7 44 24 48 ff ff ff 	mov    DWORD PTR [rsp+0x48],0x7fffffff
   1808305ca:	7f 
   1808305cb:	4c 89 74 24 40       	mov    QWORD PTR [rsp+0x40],r14
   1808305d0:	44 89 74 24 38       	mov    DWORD PTR [rsp+0x38],r14d
   1808305d5:	0f 28 d6             	movaps xmm2,xmm6
   1808305d8:	c7 44 24 30 0c 00 00 	mov    DWORD PTR [rsp+0x30],0xc
   1808305df:	00 
   1808305e0:	c7 44 24 28 00 01 00 	mov    DWORD PTR [rsp+0x28],0x100
   1808305e7:	00 
   1808305e8:	48 89 54 24 20       	mov    QWORD PTR [rsp+0x20],rdx
   1808305ed:	48 8b d0             	mov    rdx,rax
   1808305f0:	e8 6b 55 41 00       	call   0x180c45b60
   1808305f5:	48 8b 7d b8          	mov    rdi,QWORD PTR [rbp-0x48]
   1808305f9:	48 63 45 b0          	movsxd rax,DWORD PTR [rbp-0x50]
   1808305fd:	48 8d 0c 40          	lea    rcx,[rax+rax*2]
   180830601:	4c 8d 3c 8f          	lea    r15,[rdi+rcx*4]
   180830605:	49 3b ff             	cmp    rdi,r15
   180830608:	0f 84 94 03 00 00    	je     0x1808309a2
   18083060e:	44 8b 2d eb b5 d7 03 	mov    r13d,DWORD PTR [rip+0x3d7b5eb]        # 0x1845abc00
   180830615:	45 0f 57 c0          	xorps  xmm8,xmm8
   180830619:	66 44 0f 6f 25 6e 6e 	movdqa xmm12,XMMWORD PTR [rip+0x21a6e6e]        # 0x1829d7490
   180830620:	1a 02 
   180830622:	f3 44 0f 10 35 6d 6d 	movss  xmm14,DWORD PTR [rip+0x21a6d6d]        # 0x1829d7398
   180830629:	1a 02 
   18083062b:	f3 44 0f 10 3d fc 6c 	movss  xmm15,DWORD PTR [rip+0x21a6cfc]        # 0x1829d7330
   180830632:	1a 02 
   180830634:	f3 44 0f 10 2d 5f 6d 	movss  xmm13,DWORD PTR [rip+0x21a6d5f]        # 0x1829d739c
   18083063b:	1a 02 
   18083063d:	f3 44 0f 10 1d 0e 6d 	movss  xmm11,DWORD PTR [rip+0x21a6d0e]        # 0x1829d7354
   180830644:	1a 02 
   180830646:	4c 8b 05 03 b9 19 03 	mov    r8,QWORD PTR [rip+0x319b903]        # 0x1839cbf50
   18083064d:	0f 1f 00             	nop    DWORD PTR [rax]
   180830650:	8b 0f                	mov    ecx,DWORD PTR [rdi]
   180830652:	83 f9 ff             	cmp    ecx,0xffffffff
   180830655:	0f 84 36 03 00 00    	je     0x180830991
   18083065b:	4d 85 c0             	test   r8,r8
   18083065e:	0f 84 2d 03 00 00    	je     0x180830991
   180830664:	83 f9 fe             	cmp    ecx,0xfffffffe
   180830667:	74 2e                	je     0x180830697
   180830669:	8b c1                	mov    eax,ecx
   18083066b:	25 ff 7f 00 00       	and    eax,0x7fff
   180830670:	8b d0                	mov    edx,eax
   180830672:	48 c1 e8 09          	shr    rax,0x9
   180830676:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   18083067a:	4d 85 c9             	test   r9,r9
   18083067d:	74 18                	je     0x180830697
   18083067f:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180830685:	48 6b c2 70          	imul   rax,rdx,0x70
   180830689:	49 03 c1             	add    rax,r9
   18083068c:	74 09                	je     0x180830697
   18083068e:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180830691:	49 0f 45 c6          	cmovne rax,r14
   180830695:	eb 03                	jmp    0x18083069a
   180830697:	49 8b c6             	mov    rax,r14
   18083069a:	48 85 c0             	test   rax,rax
   18083069d:	0f 84 ee 02 00 00    	je     0x180830991
   1808306a3:	48 8b 18             	mov    rbx,QWORD PTR [rax]
   1808306a6:	48 85 db             	test   rbx,rbx
   1808306a9:	0f 84 e2 02 00 00    	je     0x180830991
   1808306af:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1808306b2:	48 8b cb             	mov    rcx,rbx
   1808306b5:	ff 90 38 05 00 00    	call   QWORD PTR [rax+0x538]
   1808306bb:	84 c0                	test   al,al
   1808306bd:	0f 84 c7 02 00 00    	je     0x18083098a
   1808306c3:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1808306c6:	48 8b cb             	mov    rcx,rbx
   1808306c9:	ff 90 d8 0c 00 00    	call   QWORD PTR [rax+0xcd8]
   1808306cf:	84 c0                	test   al,al
   1808306d1:	0f 85 b3 02 00 00    	jne    0x18083098a
   1808306d7:	48 8b cb             	mov    rcx,rbx
   1808306da:	e8 21 8a 41 00       	call   0x180c49100
   1808306df:	4c 8b f0             	mov    r14,rax
   1808306e2:	48 85 c0             	test   rax,rax
   1808306e5:	0f 84 9c 02 00 00    	je     0x180830987
   1808306eb:	48 8b c8             	mov    rcx,rax
   1808306ee:	e8 6d b7 a3 ff       	call   0x18026be60
   1808306f3:	41 8b 86 40 16 00 00 	mov    eax,DWORD PTR [r14+0x1640]
   1808306fa:	41 0f 2f c6          	comiss xmm0,xmm14
   1808306fe:	0f 93 c1             	setae  cl
   180830701:	83 e8 02             	sub    eax,0x2
   180830704:	83 f8 01             	cmp    eax,0x1
   180830707:	0f 96 c0             	setbe  al
   18083070a:	84 c9                	test   cl,cl
   18083070c:	75 08                	jne    0x180830716
   18083070e:	84 c0                	test   al,al
   180830710:	0f 84 71 02 00 00    	je     0x180830987
   180830716:	48 8b 86 70 18 00 00 	mov    rax,QWORD PTR [rsi+0x1870]
   18083071d:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   180830722:	48 8b 88 98 4b 00 00 	mov    rcx,QWORD PTR [rax+0x4b98]
   180830729:	66 0f 6e b8 34 4a 00 	movd   xmm7,DWORD PTR [rax+0x4a34]
   180830730:	00 
   180830731:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180830734:	0f 5b ff             	cvtdq2ps xmm7,xmm7
   180830737:	f3 0f 59 b9 80 00 00 	mulss  xmm7,DWORD PTR [rcx+0x80]
   18083073e:	00 
   18083073f:	f3 0f 58 79 78       	addss  xmm7,DWORD PTR [rcx+0x78]
   180830744:	48 8b cb             	mov    rcx,rbx
   180830747:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   18083074d:	48 8b 86 70 18 00 00 	mov    rax,QWORD PTR [rsi+0x1870]
   180830754:	48 8d 54 24 50       	lea    rdx,[rsp+0x50]
   180830759:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
   18083075d:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180830760:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   180830766:	48 8d 55 80          	lea    rdx,[rbp-0x80]
   18083076a:	48 8b cb             	mov    rcx,rbx
   18083076d:	e8 8e 65 a3 ff       	call   0x180266d00
   180830772:	49 8b 0c 24          	mov    rcx,QWORD PTR [r12]
   180830776:	48 8d 55 90          	lea    rdx,[rbp-0x70]
   18083077a:	e8 81 65 a3 ff       	call   0x180266d00
   18083077f:	f3 44 0f 10 4c 24 64 	movss  xmm9,DWORD PTR [rsp+0x64]
   180830786:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
   18083078a:	f3 44 0f 10 54 24 60 	movss  xmm10,DWORD PTR [rsp+0x60]
   180830791:	48 8b ce             	mov    rcx,rsi
   180830794:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   180830797:	f3 44 0f 5c 4c 24 54 	subss  xmm9,DWORD PTR [rsp+0x54]
   18083079e:	f3 44 0f 5c 54 24 50 	subss  xmm10,DWORD PTR [rsp+0x50]
   1808307a5:	f3 44 0f 11 45 88    	movss  DWORD PTR [rbp-0x78],xmm8
   1808307ab:	c7 44 24 68 00 00 00 	mov    DWORD PTR [rsp+0x68],0x0
   1808307b2:	00 
   1808307b3:	c7 44 24 58 00 00 00 	mov    DWORD PTR [rsp+0x58],0x0
   1808307ba:	00 
   1808307bb:	c7 45 98 00 00 00 00 	mov    DWORD PTR [rbp-0x68],0x0
   1808307c2:	ff 90 c8 05 00 00    	call   QWORD PTR [rax+0x5c8]
   1808307c8:	45 33 c0             	xor    r8d,r8d
   1808307cb:	48 8b d3             	mov    rdx,rbx
   1808307ce:	48 8b c8             	mov    rcx,rax
   1808307d1:	e8 4a 96 40 00       	call   0x180c39e20
   1808307d6:	84 c0                	test   al,al
   1808307d8:	0f 84 8d 00 00 00    	je     0x18083086b
   1808307de:	49 8b 0c 24          	mov    rcx,QWORD PTR [r12]
   1808307e2:	e8 59 b5 5e 00       	call   0x180e1bd40
   1808307e7:	0f 28 15 52 dc c8 03 	movaps xmm2,XMMWORD PTR [rip+0x3c8dc52]        # 0x1844be440
   1808307ee:	0f 28 ca             	movaps xmm1,xmm2
   1808307f1:	0f 28 c2             	movaps xmm0,xmm2
   1808307f4:	0f c6 ca 12          	shufps xmm1,xmm2,0x12
   1808307f8:	0f 10 70 10          	movups xmm6,XMMWORD PTR [rax+0x10]
   1808307fc:	0f c6 c2 09          	shufps xmm0,xmm2,0x9
   180830800:	0f 28 ee             	movaps xmm5,xmm6
   180830803:	0f c6 ee 09          	shufps xmm5,xmm6,0x9
   180830807:	0f 28 e6             	movaps xmm4,xmm6
   18083080a:	0f c6 e6 12          	shufps xmm4,xmm6,0x12
   18083080e:	0f 28 dd             	movaps xmm3,xmm5
   180830811:	0f 59 d9             	mulps  xmm3,xmm1
   180830814:	0f 59 c4             	mulps  xmm0,xmm4
   180830817:	0f c6 f6 ff          	shufps xmm6,xmm6,0xff
   18083081b:	0f 5c d8             	subps  xmm3,xmm0
   18083081e:	0f 58 db             	addps  xmm3,xmm3
   180830821:	0f 59 f3             	mulps  xmm6,xmm3
   180830824:	0f 58 f2             	addps  xmm6,xmm2
   180830827:	0f 28 d3             	movaps xmm2,xmm3
   18083082a:	0f c6 d3 12          	shufps xmm2,xmm3,0x12
   18083082e:	0f 59 d5             	mulps  xmm2,xmm5
   180830831:	0f c6 db 09          	shufps xmm3,xmm3,0x9
   180830835:	0f 59 dc             	mulps  xmm3,xmm4
   180830838:	0f 5c d3             	subps  xmm2,xmm3
   18083083b:	0f 58 d6             	addps  xmm2,xmm6
   18083083e:	0f 28 ca             	movaps xmm1,xmm2
   180830841:	0f 28 c2             	movaps xmm0,xmm2
   180830844:	0f c6 ca aa          	shufps xmm1,xmm2,0xaa
   180830848:	0f c6 c2 55          	shufps xmm0,xmm2,0x55
   18083084c:	f3 44 0f 59 c8       	mulss  xmm9,xmm0
   180830851:	f3 41 0f 59 c8       	mulss  xmm1,xmm8
   180830856:	f3 41 0f 59 d2       	mulss  xmm2,xmm10
   18083085b:	f3 44 0f 58 c9       	addss  xmm9,xmm1
   180830860:	f3 41 0f 58 d1       	addss  xmm2,xmm9
   180830865:	44 0f 2f c2          	comiss xmm8,xmm2
   180830869:	76 18                	jbe    0x180830883
   18083086b:	48 8b 86 70 18 00 00 	mov    rax,QWORD PTR [rsi+0x1870]
   180830872:	48 8b 88 98 4b 00 00 	mov    rcx,QWORD PTR [rax+0x4b98]
   180830879:	f3 0f 5c 79 7c       	subss  xmm7,DWORD PTR [rcx+0x7c]
   18083087e:	f3 41 0f 5d ff       	minss  xmm7,xmm15
   180830883:	65 48 8b 04 25 58 00 	mov    rax,QWORD PTR gs:0x58
   18083088a:	00 00 
   18083088c:	b9 48 4b 00 00       	mov    ecx,0x4b48
   180830891:	4a 8b 04 e8          	mov    rax,QWORD PTR [rax+r13*8]
   180830895:	8b 04 01             	mov    eax,DWORD PTR [rcx+rax*1]
   180830898:	39 05 5a 6c 43 03    	cmp    DWORD PTR [rip+0x3436c5a],eax        # 0x183c674f8
   18083089e:	0f 8f 00 02 00 00    	jg     0x180830aa4
   1808308a4:	f2 0f 10 45 80       	movsd  xmm0,QWORD PTR [rbp-0x80]
   1808308a9:	48 8d 4c 24 70       	lea    rcx,[rsp+0x70]
   1808308ae:	f3 0f 10 35 3e 6c 43 	movss  xmm6,DWORD PTR [rip+0x3436c3e]        # 0x183c674f4
   1808308b5:	03 
   1808308b6:	f2 0f 11 44 24 70    	movsd  QWORD PTR [rsp+0x70],xmm0
   1808308bc:	f3 44 0f 11 44 24 78 	movss  DWORD PTR [rsp+0x78],xmm8
   1808308c3:	e8 c8 8e a1 ff       	call   0x180249790
   1808308c8:	44 0f 2f c6          	comiss xmm8,xmm6
   1808308cc:	f3 0f 10 54 24 54    	movss  xmm2,DWORD PTR [rsp+0x54]
   1808308d2:	f3 0f 10 6c 24 58    	movss  xmm5,DWORD PTR [rsp+0x58]
   1808308d8:	f3 0f 10 64 24 50    	movss  xmm4,DWORD PTR [rsp+0x50]
   1808308de:	f3 0f 5c 54 24 64    	subss  xmm2,DWORD PTR [rsp+0x64]
   1808308e4:	f3 0f 5c 6c 24 68    	subss  xmm5,DWORD PTR [rsp+0x68]
   1808308ea:	f3 0f 5c 64 24 60    	subss  xmm4,DWORD PTR [rsp+0x60]
   1808308f0:	0f 28 c2             	movaps xmm0,xmm2
   1808308f3:	f3 0f 59 44 24 74    	mulss  xmm0,DWORD PTR [rsp+0x74]
   1808308f9:	0f 28 dd             	movaps xmm3,xmm5
   1808308fc:	f3 0f 59 5c 24 78    	mulss  xmm3,DWORD PTR [rsp+0x78]
   180830902:	0f 28 cc             	movaps xmm1,xmm4
   180830905:	f3 0f 59 4c 24 70    	mulss  xmm1,DWORD PTR [rsp+0x70]
   18083090b:	f3 0f 58 d8          	addss  xmm3,xmm0
   18083090f:	f3 0f 58 d9          	addss  xmm3,xmm1
   180830913:	72 2b                	jb     0x180830940
   180830915:	41 0f 2f d8          	comiss xmm3,xmm8
   180830919:	77 55                	ja     0x180830970
   18083091b:	f3 0f 59 d2          	mulss  xmm2,xmm2
   18083091f:	f3 0f 59 e4          	mulss  xmm4,xmm4
   180830923:	f3 0f 59 ed          	mulss  xmm5,xmm5
   180830927:	f3 0f 58 d4          	addss  xmm2,xmm4
   18083092b:	f3 0f 59 db          	mulss  xmm3,xmm3
   18083092f:	f3 0f 58 d5          	addss  xmm2,xmm5
   180830933:	f3 0f 59 d6          	mulss  xmm2,xmm6
   180830937:	f3 0f 59 d6          	mulss  xmm2,xmm6
   18083093b:	0f 2f d3             	comiss xmm2,xmm3
   18083093e:	eb 29                	jmp    0x180830969
   180830940:	44 0f 2f c3          	comiss xmm8,xmm3
   180830944:	77 41                	ja     0x180830987
   180830946:	f3 0f 59 d2          	mulss  xmm2,xmm2
   18083094a:	f3 0f 59 e4          	mulss  xmm4,xmm4
   18083094e:	f3 0f 59 ed          	mulss  xmm5,xmm5
   180830952:	f3 0f 58 d4          	addss  xmm2,xmm4
   180830956:	f3 0f 59 db          	mulss  xmm3,xmm3
   18083095a:	f3 0f 58 d5          	addss  xmm2,xmm5
   18083095e:	f3 0f 59 d6          	mulss  xmm2,xmm6
   180830962:	f3 0f 59 d6          	mulss  xmm2,xmm6
   180830966:	0f 2f da             	comiss xmm3,xmm2
   180830969:	0f 93 c0             	setae  al
   18083096c:	84 c0                	test   al,al
   18083096e:	74 17                	je     0x180830987
   180830970:	41 0f 28 cb          	movaps xmm1,xmm11
   180830974:	41 0f 28 c0          	movaps xmm0,xmm8
   180830978:	ff 15 b2 28 17 02    	call   QWORD PTR [rip+0x21728b2]        # 0x1829a3230
   18083097e:	0f 2f f8             	comiss xmm7,xmm0
   180830981:	0f 83 f1 00 00 00    	jae    0x180830a78
   180830987:	45 33 f6             	xor    r14d,r14d
   18083098a:	4c 8b 05 bf b5 19 03 	mov    r8,QWORD PTR [rip+0x319b5bf]        # 0x1839cbf50
   180830991:	48 83 c7 0c          	add    rdi,0xc
   180830995:	49 3b ff             	cmp    rdi,r15
   180830998:	0f 85 b2 fc ff ff    	jne    0x180830650
   18083099e:	48 8b 7d b8          	mov    rdi,QWORD PTR [rbp-0x48]
   1808309a2:	32 db                	xor    bl,bl
   1808309a4:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
   1808309a7:	33 f6                	xor    esi,esi
   1808309a9:	44 0f 28 bc 24 d0 00 	movaps xmm15,XMMWORD PTR [rsp+0xd0]
   1808309b0:	00 00 
   1808309b2:	44 0f 28 b4 24 e0 00 	movaps xmm14,XMMWORD PTR [rsp+0xe0]
   1808309b9:	00 00 
   1808309bb:	44 0f 28 ac 24 f0 00 	movaps xmm13,XMMWORD PTR [rsp+0xf0]
   1808309c2:	00 00 
   1808309c4:	44 0f 28 a4 24 00 01 	movaps xmm12,XMMWORD PTR [rsp+0x100]
   1808309cb:	00 00 
   1808309cd:	44 0f 28 9c 24 10 01 	movaps xmm11,XMMWORD PTR [rsp+0x110]
   1808309d4:	00 00 
   1808309d6:	44 0f 28 94 24 20 01 	movaps xmm10,XMMWORD PTR [rsp+0x120]
   1808309dd:	00 00 
   1808309df:	44 0f 28 8c 24 30 01 	movaps xmm9,XMMWORD PTR [rsp+0x130]
   1808309e6:	00 00 
   1808309e8:	44 0f 28 84 24 40 01 	movaps xmm8,XMMWORD PTR [rsp+0x140]
   1808309ef:	00 00 
   1808309f1:	0f 28 bc 24 50 01 00 	movaps xmm7,XMMWORD PTR [rsp+0x150]
   1808309f8:	00 
   1808309f9:	0f 28 b4 24 60 01 00 	movaps xmm6,XMMWORD PTR [rsp+0x160]
   180830a00:	00 
   180830a01:	4c 8b bc 24 b8 01 00 	mov    r15,QWORD PTR [rsp+0x1b8]
   180830a08:	00 
   180830a09:	4c 8b b4 24 b0 01 00 	mov    r14,QWORD PTR [rsp+0x1b0]
   180830a10:	00 
   180830a11:	4c 8b ac 24 a0 01 00 	mov    r13,QWORD PTR [rsp+0x1a0]
   180830a18:	00 
   180830a19:	89 75 b0             	mov    DWORD PTR [rbp-0x50],esi
   180830a1c:	a9 00 00 00 c0       	test   eax,0xc0000000
   180830a21:	75 44                	jne    0x180830a67

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180830a23 <.text+0x82fa23>:
   180830a23:	48 85 ff             	test   rdi,rdi
   180830a26:	74 1c                	je     0x180830a44
   180830a28:	48 8b 05 e9 2a 17 02 	mov    rax,QWORD PTR [rip+0x2172ae9]        # 0x1829a3518
   180830a2f:	48 8b d7             	mov    rdx,rdi
   180830a32:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180830a35:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180830a38:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180830a3b:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
   180830a3e:	8b fe                	mov    edi,esi
   180830a40:	48 89 75 b8          	mov    QWORD PTR [rbp-0x48],rsi
   180830a44:	89 75 c0             	mov    DWORD PTR [rbp-0x40],esi
   180830a47:	a9 00 00 00 c0       	test   eax,0xc0000000
   180830a4c:	75 19                	jne    0x180830a67
   180830a4e:	48 85 ff             	test   rdi,rdi
   180830a51:	74 14                	je     0x180830a67
   180830a53:	48 8b 0d be 2a 17 02 	mov    rcx,QWORD PTR [rip+0x2172abe]        # 0x1829a3518
   180830a5a:	48 8b d7             	mov    rdx,rdi
   180830a5d:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   180830a60:	4c 8b 01             	mov    r8,QWORD PTR [rcx]
   180830a63:	41 ff 50 18          	call   QWORD PTR [r8+0x18]
   180830a67:	0f b6 c3             	movzx  eax,bl
   180830a6a:	48 81 c4 70 01 00 00 	add    rsp,0x170
   180830a71:	41 5c                	pop    r12
   180830a73:	5f                   	pop    rdi
   180830a74:	5e                   	pop    rsi
   180830a75:	5b                   	pop    rbx
   180830a76:	5d                   	pop    rbp
   180830a77:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180830a78 <.text+0x82fa78>:
   180830a78:	48 8b 7d b8          	mov    rdi,QWORD PTR [rbp-0x48]
   180830a7c:	48 b8 00 00 00 00 00 	movabs rax,0x40000000000
   180830a83:	04 00 00 
   180830a86:	48 09 86 38 17 00 00 	or     QWORD PTR [rsi+0x1738],rax
   180830a8d:	b3 01                	mov    bl,0x1
   180830a8f:	e9 10 ff ff ff       	jmp    0x1808309a4

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180830a94 <.text+0x82fa94>:
   180830a94:	32 c0                	xor    al,al
   180830a96:	48 81 c4 70 01 00 00 	add    rsp,0x170
   180830a9d:	41 5c                	pop    r12
   180830a9f:	5f                   	pop    rdi
   180830aa0:	5e                   	pop    rsi
   180830aa1:	5b                   	pop    rbx
   180830aa2:	5d                   	pop    rbp
   180830aa3:	c3                   	ret

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180830aa4 <.text+0x82faa4>:
   180830aa4:	48 8d 0d 4d 6a 43 03 	lea    rcx,[rip+0x3436a4d]        # 0x183c674f8
   180830aab:	e8 0c c8 09 02       	call   0x1828cd2bc
   180830ab0:	83 3d 41 6a 43 03 ff 	cmp    DWORD PTR [rip+0x3436a41],0xffffffff        # 0x183c674f8
   180830ab7:	0f 85 e7 fd ff ff    	jne    0x1808308a4
   180830abd:	41 0f 28 c5          	movaps xmm0,xmm13
   180830ac1:	ff 15 a1 27 17 02    	call   QWORD PTR [rip+0x21727a1]        # 0x1829a3268
   180830ac7:	41 0f 54 c4          	andps  xmm0,xmm12
   180830acb:	48 8d 0d 26 6a 43 03 	lea    rcx,[rip+0x3436a26]        # 0x183c674f8
   180830ad2:	f3 0f 11 05 1a 6a 43 	movss  DWORD PTR [rip+0x3436a1a],xmm0        # 0x183c674f4
   180830ad9:	03 
   180830ada:	e8 71 c7 09 02       	call   0x1828cd250
   180830adf:	e9 c0 fd ff ff       	jmp    0x1808308a4

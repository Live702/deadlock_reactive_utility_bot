
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d35440 <.text+0xd34440>:
   180d35440:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   180d35445:	48 89 74 24 20       	mov    QWORD PTR [rsp+0x20],rsi
   180d3544a:	57                   	push   rdi
   180d3544b:	41 54                	push   r12
   180d3544d:	41 55                	push   r13
   180d3544f:	41 56                	push   r14
   180d35451:	41 57                	push   r15
   180d35453:	48 83 ec 50          	sub    rsp,0x50
   180d35457:	48 8b f2             	mov    rsi,rdx
   180d3545a:	4c 8b e1             	mov    r12,rcx
   180d3545d:	48 8b d1             	mov    rdx,rcx
   180d35460:	48 8d 8c 24 88 00 00 	lea    rcx,[rsp+0x88]
   180d35467:	00 
   180d35468:	e8 b3 9c 8e ff       	call   0x18061f120
   180d3546d:	48 8d 54 24 40       	lea    rdx,[rsp+0x40]
   180d35472:	48 8d 8c 24 88 00 00 	lea    rcx,[rsp+0x88]
   180d35479:	00 
   180d3547a:	e8 11 86 8f ff       	call   0x18062da90
   180d3547f:	4c 8b 44 24 48       	mov    r8,QWORD PTR [rsp+0x48]
   180d35484:	4c 8d 2d 65 d2 04 03 	lea    r13,[rip+0x304d265]        # 0x183d826f0
   180d3548b:	8b 44 24 40          	mov    eax,DWORD PTR [rsp+0x40]
   180d3548f:	44 8b 35 6a 67 87 03 	mov    r14d,DWORD PTR [rip+0x387676a]        # 0x1845abc00
   180d35496:	65 4c 8b 3c 25 58 00 	mov    r15,QWORD PTR gs:0x58
   180d3549d:	00 00 
   180d3549f:	4c 89 44 24 38       	mov    QWORD PTR [rsp+0x38],r8
   180d354a4:	89 44 24 30          	mov    DWORD PTR [rsp+0x30],eax
   180d354a8:	48 89 ac 24 80 00 00 	mov    QWORD PTR [rsp+0x80],rbp
   180d354af:	00 
   180d354b0:	83 7c 24 30 ff       	cmp    DWORD PTR [rsp+0x30],0xffffffff
   180d354b5:	48 8d 1d 14 cf dd 01 	lea    rbx,[rip+0x1ddcf14]        # 0x182b123d0
   180d354bc:	b8 48 4b 00 00       	mov    eax,0x4b48
   180d354c1:	0f 84 8c 01 00 00    	je     0x180d35653
   180d354c7:	8b c8                	mov    ecx,eax
   180d354c9:	4b 8b 04 f7          	mov    rax,QWORD PTR [r15+r14*8]
   180d354cd:	8b 04 01             	mov    eax,DWORD PTR [rcx+rax*1]
   180d354d0:	39 05 2a d2 04 03    	cmp    DWORD PTR [rip+0x304d22a],eax        # 0x183d82700
   180d354d6:	0f 8f b7 01 00 00    	jg     0x180d35693
   180d354dc:	eb 05                	jmp    0x180d354e3
   180d354de:	4c 8b 44 24 38       	mov    r8,QWORD PTR [rsp+0x38]
   180d354e3:	4d 85 c0             	test   r8,r8
   180d354e6:	75 05                	jne    0x180d354ed
   180d354e8:	49 8b cd             	mov    rcx,r13
   180d354eb:	eb 1a                	jmp    0x180d35507
   180d354ed:	49 8b 00             	mov    rax,QWORD PTR [r8]
   180d354f0:	49 8b c8             	mov    rcx,r8
   180d354f3:	8b 54 24 30          	mov    edx,DWORD PTR [rsp+0x30]
   180d354f7:	ff 90 18 01 00 00    	call   QWORD PTR [rax+0x118]
   180d354fd:	48 85 c0             	test   rax,rax
   180d35500:	49 8b cd             	mov    rcx,r13
   180d35503:	48 0f 45 c8          	cmovne rcx,rax
   180d35507:	e8 24 a0 8e ff       	call   0x18061f530
   180d3550c:	48 8b c8             	mov    rcx,rax
   180d3550f:	48 8b f8             	mov    rdi,rax
   180d35512:	e8 79 76 0e 00       	call   0x180e1cb90
   180d35517:	49 8b cc             	mov    rcx,r12
   180d3551a:	48 8b d8             	mov    rbx,rax
   180d3551d:	e8 6e 76 0e 00       	call   0x180e1cb90
   180d35522:	f3 0f 10 13          	movss  xmm2,DWORD PTR [rbx]
   180d35526:	48 8b d7             	mov    rdx,rdi
   180d35529:	f3 0f 10 5b 04       	movss  xmm3,DWORD PTR [rbx+0x4]
   180d3552e:	49 8b cc             	mov    rcx,r12
   180d35531:	48 89 7c 24 40       	mov    QWORD PTR [rsp+0x40],rdi
   180d35536:	f2 0f 10 08          	movsd  xmm1,QWORD PTR [rax]
   180d3553a:	0f 28 c1             	movaps xmm0,xmm1
   180d3553d:	f3 0f 5c d1          	subss  xmm2,xmm1
   180d35541:	f3 0f 10 4b 08       	movss  xmm1,DWORD PTR [rbx+0x8]
   180d35546:	f3 0f 5c 48 08       	subss  xmm1,DWORD PTR [rax+0x8]
   180d3554b:	49 8b 04 24          	mov    rax,QWORD PTR [r12]
   180d3554f:	0f c6 c0 55          	shufps xmm0,xmm0,0x55
   180d35553:	f3 0f 5c d8          	subss  xmm3,xmm0
   180d35557:	f3 0f 59 d2          	mulss  xmm2,xmm2
   180d3555b:	f3 0f 59 c9          	mulss  xmm1,xmm1
   180d3555f:	f3 0f 59 db          	mulss  xmm3,xmm3
   180d35563:	f3 0f 58 da          	addss  xmm3,xmm2
   180d35567:	f3 0f 58 d9          	addss  xmm3,xmm1
   180d3556b:	f3 0f 11 5c 24 48    	movss  DWORD PTR [rsp+0x48],xmm3
   180d35571:	ff 90 58 10 00 00    	call   QWORD PTR [rax+0x1058]
   180d35577:	48 63 2e             	movsxd rbp,DWORD PTR [rsi]
   180d3557a:	89 44 24 4c          	mov    DWORD PTR [rsp+0x4c],eax
   180d3557e:	3b 6e 10             	cmp    ebp,DWORD PTR [rsi+0x10]
   180d35581:	0f 85 a3 00 00 00    	jne    0x180d3562a
   180d35587:	f7 46 14 00 00 00 40 	test   DWORD PTR [rsi+0x14],0x40000000
   180d3558e:	0f 85 96 00 00 00    	jne    0x180d3562a
   180d35594:	8b 4e 10             	mov    ecx,DWORD PTR [rsi+0x10]
   180d35597:	81 f9 fe ff ff 7f    	cmp    ecx,0x7ffffffe
   180d3559d:	7e 0b                	jle    0x180d355aa
   180d3559f:	ba 01 00 00 00       	mov    edx,0x1
   180d355a4:	ff 15 86 dd c6 01    	call   QWORD PTR [rip+0x1c6dd86]        # 0x1829a3330
   180d355aa:	8b 4e 10             	mov    ecx,DWORD PTR [rsi+0x10]
   180d355ad:	41 b9 10 00 00 00    	mov    r9d,0x10
   180d355b3:	8b 56 14             	mov    edx,DWORD PTR [rsi+0x14]
   180d355b6:	81 e2 ff ff ff 3f    	and    edx,0x3fffffff
   180d355bc:	8d 79 01             	lea    edi,[rcx+0x1]
   180d355bf:	44 8b c7             	mov    r8d,edi
   180d355c2:	ff 15 78 dd c6 01    	call   QWORD PTR [rip+0x1c6dd78]        # 0x1829a3340
   180d355c8:	8b d8                	mov    ebx,eax
   180d355ca:	3b c7                	cmp    eax,edi
   180d355cc:	7d 20                	jge    0x180d355ee
   180d355ce:	85 c0                	test   eax,eax
   180d355d0:	75 0e                	jne    0x180d355e0
   180d355d2:	83 ff ff             	cmp    edi,0xffffffff
   180d355d5:	7f 09                	jg     0x180d355e0
   180d355d7:	bb ff ff ff ff       	mov    ebx,0xffffffff
   180d355dc:	eb 10                	jmp    0x180d355ee
   180d355de:	66 90                	xchg   ax,ax
   180d355e0:	8d 04 3b             	lea    eax,[rbx+rdi*1]
   180d355e3:	99                   	cdq
   180d355e4:	2b c2                	sub    eax,edx
   180d355e6:	d1 f8                	sar    eax,1
   180d355e8:	8b d8                	mov    ebx,eax
   180d355ea:	3b c7                	cmp    eax,edi
   180d355ec:	7c f2                	jl     0x180d355e0
   180d355ee:	4c 63 4e 10          	movsxd r9,DWORD PTR [rsi+0x10]
   180d355f2:	48 8b 4e 08          	mov    rcx,QWORD PTR [rsi+0x8]
   180d355f6:	49 c1 e1 04          	shl    r9,0x4
   180d355fa:	f7 46 14 00 00 00 c0 	test   DWORD PTR [rsi+0x14],0xc0000000
   180d35601:	4c 63 c3             	movsxd r8,ebx
   180d35604:	0f 94 c2             	sete   dl
   180d35607:	49 c1 e0 04          	shl    r8,0x4
   180d3560b:	ff 15 27 dd c6 01    	call   QWORD PTR [rip+0x1c6dd27]        # 0x1829a3338
   180d35611:	48 89 46 08          	mov    QWORD PTR [rsi+0x8],rax
   180d35615:	8b 46 14             	mov    eax,DWORD PTR [rsi+0x14]
   180d35618:	a9 00 00 00 c0       	test   eax,0xc0000000
   180d3561d:	74 08                	je     0x180d35627
   180d3561f:	25 ff ff ff 3f       	and    eax,0x3fffffff
   180d35624:	89 46 14             	mov    DWORD PTR [rsi+0x14],eax
   180d35627:	89 5e 10             	mov    DWORD PTR [rsi+0x10],ebx
   180d3562a:	ff 06                	inc    DWORD PTR [rsi]
   180d3562c:	48 8b cd             	mov    rcx,rbp
   180d3562f:	48 8b 46 08          	mov    rax,QWORD PTR [rsi+0x8]
   180d35633:	48 03 c9             	add    rcx,rcx
   180d35636:	0f 10 44 24 40       	movups xmm0,XMMWORD PTR [rsp+0x40]
   180d3563b:	0f 11 04 c8          	movups XMMWORD PTR [rax+rcx*8],xmm0
   180d3563f:	48 8d 4c 24 30       	lea    rcx,[rsp+0x30]
   180d35644:	e8 47 9f 8e ff       	call   0x18061f590
   180d35649:	4c 8b 44 24 38       	mov    r8,QWORD PTR [rsp+0x38]
   180d3564e:	e9 5d fe ff ff       	jmp    0x180d354b0
   180d35653:	4c 63 06             	movsxd r8,DWORD PTR [rsi]
   180d35656:	48 8b 4e 08          	mov    rcx,QWORD PTR [rsi+0x8]
   180d3565a:	49 8b d0             	mov    rdx,r8
   180d3565d:	44 0f b6 8c 24 88 00 	movzx  r9d,BYTE PTR [rsp+0x88]
   180d35664:	00 00 
   180d35666:	48 c1 e2 04          	shl    rdx,0x4
   180d3566a:	48 03 d1             	add    rdx,rcx
   180d3566d:	48 8b ac 24 80 00 00 	mov    rbp,QWORD PTR [rsp+0x80]
   180d35674:	00 
   180d35675:	4c 8d 5c 24 50       	lea    r11,[rsp+0x50]
   180d3567a:	49 8b 5b 40          	mov    rbx,QWORD PTR [r11+0x40]
   180d3567e:	49 8b 73 48          	mov    rsi,QWORD PTR [r11+0x48]
   180d35682:	49 8b e3             	mov    rsp,r11
   180d35685:	41 5f                	pop    r15
   180d35687:	41 5e                	pop    r14
   180d35689:	41 5d                	pop    r13
   180d3568b:	41 5c                	pop    r12
   180d3568d:	5f                   	pop    rdi
   180d3568e:	e9 cd 23 ff ff       	jmp    0x180d27a60
   180d35693:	48 8d 0d 66 d0 04 03 	lea    rcx,[rip+0x304d066]        # 0x183d82700
   180d3569a:	e8 1d 7c b9 01       	call   0x1828cd2bc
   180d3569f:	83 3d 5a d0 04 03 ff 	cmp    DWORD PTR [rip+0x304d05a],0xffffffff        # 0x183d82700
   180d356a6:	0f 85 32 fe ff ff    	jne    0x180d354de
   180d356ac:	48 8d 0d fd 3b c1 01 	lea    rcx,[rip+0x1c13bfd]        # 0x1829492b0
   180d356b3:	48 89 1d 36 d0 04 03 	mov    QWORD PTR [rip+0x304d036],rbx        # 0x183d826f0
   180d356ba:	c7 05 34 d0 04 03 ff 	mov    DWORD PTR [rip+0x304d034],0xffffffff        # 0x183d826f8
   180d356c1:	ff ff ff 
   180d356c4:	e8 ef 7f b9 01       	call   0x1828cd6b8
   180d356c9:	48 8d 0d 30 d0 04 03 	lea    rcx,[rip+0x304d030]        # 0x183d82700
   180d356d0:	e8 7b 7b b9 01       	call   0x1828cd250
   180d356d5:	e9 04 fe ff ff       	jmp    0x180d354de

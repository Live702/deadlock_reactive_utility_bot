
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018084c5ac <.text+0x84b5ac>:
   18084c5ac:	0f 29 bc 24 c0 00 00 	movaps XMMWORD PTR [rsp+0xc0],xmm7
   18084c5b3:	00 
   18084c5b4:	45 33 c0             	xor    r8d,r8d
   18084c5b7:	44 0f 29 84 24 b0 00 	movaps XMMWORD PTR [rsp+0xb0],xmm8
   18084c5be:	00 00 
   18084c5c0:	44 0f 29 8c 24 a0 00 	movaps XMMWORD PTR [rsp+0xa0],xmm9
   18084c5c7:	00 00 
   18084c5c9:	44 0f 29 94 24 90 00 	movaps XMMWORD PTR [rsp+0x90],xmm10
   18084c5d0:	00 00 
   18084c5d2:	44 0f 29 9c 24 80 00 	movaps XMMWORD PTR [rsp+0x80],xmm11
   18084c5d9:	00 00 
   18084c5db:	44 0f 29 64 24 70    	movaps XMMWORD PTR [rsp+0x70],xmm12
   18084c5e1:	44 0f 29 6c 24 60    	movaps XMMWORD PTR [rsp+0x60],xmm13
   18084c5e7:	e8 94 f1 32 00       	call   0x180b7b780
   18084c5ec:	8b 8f 6c 17 00 00    	mov    ecx,DWORD PTR [rdi+0x176c]
   18084c5f2:	33 f6                	xor    esi,esi
   18084c5f4:	83 f9 ff             	cmp    ecx,0xffffffff
   18084c5f7:	74 4c                	je     0x18084c645
   18084c5f9:	4c 8b 05 50 f9 17 03 	mov    r8,QWORD PTR [rip+0x317f950]        # 0x1839cbf50
   18084c600:	4d 85 c0             	test   r8,r8
   18084c603:	74 40                	je     0x18084c645
   18084c605:	83 f9 fe             	cmp    ecx,0xfffffffe
   18084c608:	74 2e                	je     0x18084c638
   18084c60a:	8b c1                	mov    eax,ecx
   18084c60c:	25 ff 7f 00 00       	and    eax,0x7fff
   18084c611:	8b d0                	mov    edx,eax
   18084c613:	48 c1 e8 09          	shr    rax,0x9
   18084c617:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   18084c61b:	4d 85 c9             	test   r9,r9
   18084c61e:	74 18                	je     0x18084c638
   18084c620:	81 e2 ff 01 00 00    	and    edx,0x1ff
   18084c626:	48 6b c2 70          	imul   rax,rdx,0x70
   18084c62a:	49 03 c1             	add    rax,r9
   18084c62d:	74 09                	je     0x18084c638
   18084c62f:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   18084c632:	48 0f 45 c6          	cmovne rax,rsi
   18084c636:	eb 03                	jmp    0x18084c63b
   18084c638:	48 8b c6             	mov    rax,rsi
   18084c63b:	48 85 c0             	test   rax,rax
   18084c63e:	74 05                	je     0x18084c645
   18084c640:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18084c643:	eb 03                	jmp    0x18084c648
   18084c645:	48 8b ce             	mov    rcx,rsi
   18084c648:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18084c64b:	4c 8d 45 a7          	lea    r8,[rbp-0x59]
   18084c64f:	41 b1 01             	mov    r9b,0x1
   18084c652:	48 8d 55 b7          	lea    rdx,[rbp-0x49]
   18084c656:	ff 90 10 06 00 00    	call   QWORD PTR [rax+0x610]
   18084c65c:	8b 97 6c 17 00 00    	mov    edx,DWORD PTR [rdi+0x176c]
   18084c662:	f3 0f 10 50 08       	movss  xmm2,DWORD PTR [rax+0x8]
   18084c667:	f3 0f 10 48 04       	movss  xmm1,DWORD PTR [rax+0x4]
   18084c66c:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   18084c670:	f3 0f 5c 55 af       	subss  xmm2,DWORD PTR [rbp-0x51]
   18084c675:	f3 0f 5c 4d ab       	subss  xmm1,DWORD PTR [rbp-0x55]
   18084c67a:	f3 0f 5c 45 a7       	subss  xmm0,DWORD PTR [rbp-0x59]
   18084c67f:	f3 0f 11 55 9f       	movss  DWORD PTR [rbp-0x61],xmm2
   18084c684:	f3 0f 11 4d 9b       	movss  DWORD PTR [rbp-0x65],xmm1
   18084c689:	f3 0f 11 45 97       	movss  DWORD PTR [rbp-0x69],xmm0
   18084c68e:	83 fa ff             	cmp    edx,0xffffffff
   18084c691:	74 4c                	je     0x18084c6df
   18084c693:	4c 8b 05 b6 f8 17 03 	mov    r8,QWORD PTR [rip+0x317f8b6]        # 0x1839cbf50
   18084c69a:	4d 85 c0             	test   r8,r8
   18084c69d:	74 40                	je     0x18084c6df
   18084c69f:	83 fa fe             	cmp    edx,0xfffffffe
   18084c6a2:	74 2e                	je     0x18084c6d2
   18084c6a4:	8b c2                	mov    eax,edx
   18084c6a6:	25 ff 7f 00 00       	and    eax,0x7fff
   18084c6ab:	8b c8                	mov    ecx,eax
   18084c6ad:	48 c1 e8 09          	shr    rax,0x9
   18084c6b1:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   18084c6b5:	4d 85 c9             	test   r9,r9
   18084c6b8:	74 18                	je     0x18084c6d2
   18084c6ba:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   18084c6c0:	48 6b c1 70          	imul   rax,rcx,0x70
   18084c6c4:	49 03 c1             	add    rax,r9
   18084c6c7:	74 09                	je     0x18084c6d2
   18084c6c9:	39 50 10             	cmp    DWORD PTR [rax+0x10],edx
   18084c6cc:	48 0f 45 c6          	cmovne rax,rsi
   18084c6d0:	eb 03                	jmp    0x18084c6d5
   18084c6d2:	48 8b c6             	mov    rax,rsi
   18084c6d5:	48 85 c0             	test   rax,rax
   18084c6d8:	74 05                	je     0x18084c6df
   18084c6da:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18084c6dd:	eb 03                	jmp    0x18084c6e2
   18084c6df:	48 8b ce             	mov    rcx,rsi
   18084c6e2:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18084c6e5:	ff 90 38 05 00 00    	call   QWORD PTR [rax+0x538]
   18084c6eb:	45 0f 57 e4          	xorps  xmm12,xmm12
   18084c6ef:	84 c0                	test   al,al
   18084c6f1:	74 3a                	je     0x18084c72d
   18084c6f3:	f3 0f 10 45 97       	movss  xmm0,DWORD PTR [rbp-0x69]
   18084c6f8:	48 8d 4d b7          	lea    rcx,[rbp-0x49]
   18084c6fc:	48 8b 05 dd 60 41 03 	mov    rax,QWORD PTR [rip+0x34160dd]        # 0x183c627e0
   18084c703:	f3 41 0f 58 c4       	addss  xmm0,xmm12
   18084c708:	f3 0f 10 4d 9b       	movss  xmm1,DWORD PTR [rbp-0x65]
   18084c70d:	f3 41 0f 58 cc       	addss  xmm1,xmm12
   18084c712:	f3 0f 11 45 b7       	movss  DWORD PTR [rbp-0x49],xmm0
   18084c717:	f3 0f 10 45 9f       	movss  xmm0,DWORD PTR [rbp-0x61]
   18084c71c:	f3 0f 58 40 58       	addss  xmm0,DWORD PTR [rax+0x58]
   18084c721:	f3 0f 11 4d bb       	movss  DWORD PTR [rbp-0x45],xmm1
   18084c726:	f3 0f 11 45 bf       	movss  DWORD PTR [rbp-0x41],xmm0
   18084c72b:	eb 04                	jmp    0x18084c731
   18084c72d:	48 8d 4d 97          	lea    rcx,[rbp-0x69]
   18084c731:	e8 9a ff 4c 01       	call   0x181d1c6d0
   18084c736:	8b 8f 6c 17 00 00    	mov    ecx,DWORD PTR [rdi+0x176c]
   18084c73c:	44 0f 28 c8          	movaps xmm9,xmm0
   18084c740:	83 f9 ff             	cmp    ecx,0xffffffff
   18084c743:	74 4c                	je     0x18084c791
   18084c745:	4c 8b 05 04 f8 17 03 	mov    r8,QWORD PTR [rip+0x317f804]        # 0x1839cbf50
   18084c74c:	4d 85 c0             	test   r8,r8
   18084c74f:	74 40                	je     0x18084c791
   18084c751:	83 f9 fe             	cmp    ecx,0xfffffffe
   18084c754:	74 2e                	je     0x18084c784
   18084c756:	8b c1                	mov    eax,ecx
   18084c758:	25 ff 7f 00 00       	and    eax,0x7fff
   18084c75d:	8b d0                	mov    edx,eax
   18084c75f:	48 c1 e8 09          	shr    rax,0x9
   18084c763:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   18084c767:	4d 85 c9             	test   r9,r9
   18084c76a:	74 18                	je     0x18084c784
   18084c76c:	81 e2 ff 01 00 00    	and    edx,0x1ff
   18084c772:	48 6b c2 70          	imul   rax,rdx,0x70
   18084c776:	49 03 c1             	add    rax,r9
   18084c779:	74 09                	je     0x18084c784
   18084c77b:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   18084c77e:	48 0f 45 c6          	cmovne rax,rsi
   18084c782:	eb 03                	jmp    0x18084c787
   18084c784:	48 8b c6             	mov    rax,rsi
   18084c787:	48 85 c0             	test   rax,rax
   18084c78a:	74 05                	je     0x18084c791
   18084c78c:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18084c78f:	eb 03                	jmp    0x18084c794
   18084c791:	48 8b ce             	mov    rcx,rsi
   18084c794:	e8 f7 03 5d 00       	call   0x180e1cb90
   18084c799:	48 8b cf             	mov    rcx,rdi
   18084c79c:	48 8b d8             	mov    rbx,rax
   18084c79f:	e8 ec 03 5d 00       	call   0x180e1cb90
   18084c7a4:	f3 0f 10 53 08       	movss  xmm2,DWORD PTR [rbx+0x8]
   18084c7a9:	48 8d 4d b7          	lea    rcx,[rbp-0x49]
   18084c7ad:	f3 0f 10 4b 04       	movss  xmm1,DWORD PTR [rbx+0x4]
   18084c7b2:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   18084c7b6:	f3 0f 5c 50 08       	subss  xmm2,DWORD PTR [rax+0x8]
   18084c7bb:	f3 0f 5c 48 04       	subss  xmm1,DWORD PTR [rax+0x4]
   18084c7c0:	f3 0f 5c 00          	subss  xmm0,DWORD PTR [rax]
   18084c7c4:	f3 0f 11 55 bf       	movss  DWORD PTR [rbp-0x41],xmm2
   18084c7c9:	f3 0f 11 4d bb       	movss  DWORD PTR [rbp-0x45],xmm1
   18084c7ce:	f3 0f 11 45 b7       	movss  DWORD PTR [rbp-0x49],xmm0
   18084c7d3:	e8 18 00 4d 01       	call   0x181d1c7f0
   18084c7d8:	f3 44 0f 10 af 4c 17 	movss  xmm13,DWORD PTR [rdi+0x174c]
   18084c7df:	00 00 
   18084c7e1:	44 0f 28 c0          	movaps xmm8,xmm0
   18084c7e5:	f3 0f 10 87 40 17 00 	movss  xmm0,DWORD PTR [rdi+0x1740]
   18084c7ec:	00 
   18084c7ed:	41 0f 2e c5          	ucomiss xmm0,xmm13
   18084c7f1:	f3 44 0f 10 15 a6 ac 	movss  xmm10,DWORD PTR [rip+0x218aca6]        # 0x1829d74a0
   18084c7f8:	18 02 
   18084c7fa:	0f 8a c7 00 00 00    	jp     0x18084c8c7
   18084c800:	0f 85 c1 00 00 00    	jne    0x18084c8c7
   18084c806:	f3 0f 10 87 44 17 00 	movss  xmm0,DWORD PTR [rdi+0x1744]
   18084c80d:	00 
   18084c80e:	0f 2e 87 50 17 00 00 	ucomiss xmm0,DWORD PTR [rdi+0x1750]
   18084c815:	0f 8a ac 00 00 00    	jp     0x18084c8c7
   18084c81b:	0f 85 a6 00 00 00    	jne    0x18084c8c7
   18084c821:	f3 0f 10 87 48 17 00 	movss  xmm0,DWORD PTR [rdi+0x1748]
   18084c828:	00 
   18084c829:	0f 2e 87 54 17 00 00 	ucomiss xmm0,DWORD PTR [rdi+0x1754]
   18084c830:	0f 8a 91 00 00 00    	jp     0x18084c8c7
   18084c836:	0f 85 8b 00 00 00    	jne    0x18084c8c7
   18084c83c:	48 8b 05 7d 5f 41 03 	mov    rax,QWORD PTR [rip+0x3415f7d]        # 0x183c627c0
   18084c843:	f3 0f 10 70 58       	movss  xmm6,DWORD PTR [rax+0x58]
   18084c848:	0f 28 fe             	movaps xmm7,xmm6
   18084c84b:	0f 28 ce             	movaps xmm1,xmm6
   18084c84e:	41 0f 57 fa          	xorps  xmm7,xmm10
   18084c852:	0f 28 c7             	movaps xmm0,xmm7
   18084c855:	ff 15 d5 69 15 02    	call   QWORD PTR [rip+0x21569d5]        # 0x1829a3230
   18084c85b:	f3 0f 11 87 44 17 00 	movss  DWORD PTR [rdi+0x1744],xmm0
   18084c862:	00 
   18084c863:	0f 28 ce             	movaps xmm1,xmm6
   18084c866:	0f 28 c7             	movaps xmm0,xmm7
   18084c869:	ff 15 c1 69 15 02    	call   QWORD PTR [rip+0x21569c1]        # 0x1829a3230
   18084c86f:	f3 0f 11 87 40 17 00 	movss  DWORD PTR [rdi+0x1740],xmm0
   18084c876:	00 
   18084c877:	48 8b 05 52 5f 41 03 	mov    rax,QWORD PTR [rip+0x3415f52]        # 0x183c627d0
   18084c87e:	f3 0f 10 8f 50 17 00 	movss  xmm1,DWORD PTR [rdi+0x1750]
   18084c885:	00 
   18084c886:	f3 0f 10 87 44 17 00 	movss  xmm0,DWORD PTR [rdi+0x1744]
   18084c88d:	00 
   18084c88e:	f3 0f 10 70 58       	movss  xmm6,DWORD PTR [rax+0x58]
   18084c893:	0f 28 d6             	movaps xmm2,xmm6
   18084c896:	e8 95 bf d7 01       	call   0x1825c8830
   18084c89b:	f3 0f 11 87 50 17 00 	movss  DWORD PTR [rdi+0x1750],xmm0
   18084c8a2:	00 
   18084c8a3:	0f 28 d6             	movaps xmm2,xmm6
   18084c8a6:	f3 0f 10 8f 4c 17 00 	movss  xmm1,DWORD PTR [rdi+0x174c]
   18084c8ad:	00 
   18084c8ae:	f3 0f 10 87 40 17 00 	movss  xmm0,DWORD PTR [rdi+0x1740]
   18084c8b5:	00 
   18084c8b6:	e8 75 bf d7 01       	call   0x1825c8830
   18084c8bb:	f3 0f 11 87 4c 17 00 	movss  DWORD PTR [rdi+0x174c],xmm0
   18084c8c2:	00 
   18084c8c3:	44 0f 28 e8          	movaps xmm13,xmm0
   18084c8c7:	f3 0f 10 8f b4 17 00 	movss  xmm1,DWORD PTR [rdi+0x17b4]
   18084c8ce:	00 
   18084c8cf:	41 0f 28 d9          	movaps xmm3,xmm9
   18084c8d3:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   18084c8da:	f3 0f 5c d9          	subss  xmm3,xmm1
   18084c8de:	f3 0f 10 90 4c 03 00 	movss  xmm2,DWORD PTR [rax+0x34c]
   18084c8e5:	00 
   18084c8e6:	0f 2f da             	comiss xmm3,xmm2
   18084c8e9:	76 06                	jbe    0x18084c8f1
   18084c8eb:	f3 0f 58 ca          	addss  xmm1,xmm2
   18084c8ef:	eb 16                	jmp    0x18084c907
   18084c8f1:	0f 28 c2             	movaps xmm0,xmm2
   18084c8f4:	41 0f 57 c2          	xorps  xmm0,xmm10
   18084c8f8:	0f 2f c3             	comiss xmm0,xmm3
   18084c8fb:	76 06                	jbe    0x18084c903
   18084c8fd:	f3 0f 5c ca          	subss  xmm1,xmm2
   18084c901:	eb 04                	jmp    0x18084c907
   18084c903:	41 0f 28 c9          	movaps xmm1,xmm9
   18084c907:	f3 44 0f 10 15 10 ab 	movss  xmm10,DWORD PTR [rip+0x218ab10]        # 0x1829d7420
   18084c90e:	18 02 
   18084c910:	f3 44 0f 58 e9       	addss  xmm13,xmm1
   18084c915:	f3 44 0f 10 0d be aa 	movss  xmm9,DWORD PTR [rip+0x218aabe]        # 0x1829d73dc
   18084c91c:	18 02 
   18084c91e:	f3 0f 10 3d ae aa 18 	movss  xmm7,DWORD PTR [rip+0x218aaae]        # 0x1829d73d4
   18084c925:	02 
   18084c926:	f3 0f 11 8f b4 17 00 	movss  DWORD PTR [rdi+0x17b4],xmm1
   18084c92d:	00 
   18084c92e:	f3 0f 10 b7 ac 17 00 	movss  xmm6,DWORD PTR [rdi+0x17ac]
   18084c935:	00 
   18084c936:	41 0f 2f f2          	comiss xmm6,xmm10
   18084c93a:	f3 44 0f 58 87 50 17 	addss  xmm8,DWORD PTR [rdi+0x1750]
   18084c941:	00 00 
   18084c943:	f3 44 0f 10 98 4c 03 	movss  xmm11,DWORD PTR [rax+0x34c]
   18084c94a:	00 00 
   18084c94c:	72 05                	jb     0x18084c953
   18084c94e:	0f 2f fe             	comiss xmm7,xmm6
   18084c951:	73 2a                	jae    0x18084c97d
   18084c953:	0f 28 c6             	movaps xmm0,xmm6
   18084c956:	f3 0f 59 05 9e a9 18 	mulss  xmm0,DWORD PTR [rip+0x218a99e]        # 0x1829d72fc
   18084c95d:	02 
   18084c95e:	f3 0f 58 05 ca a9 18 	addss  xmm0,DWORD PTR [rip+0x218a9ca]        # 0x1829d7330
   18084c965:	02 
   18084c966:	e8 31 f6 08 02       	call   0x1828dbf9c
   18084c96b:	f3 41 0f 59 c1       	mulss  xmm0,xmm9
   18084c970:	f3 0f 5c f0          	subss  xmm6,xmm0
   18084c974:	f3 41 0f 5f f2       	maxss  xmm6,xmm10
   18084c979:	f3 0f 5d f7          	minss  xmm6,xmm7
   18084c97d:	44 0f 2f e6          	comiss xmm12,xmm6
   18084c981:	76 05                	jbe    0x18084c988
   18084c983:	f3 41 0f 58 f1       	addss  xmm6,xmm9
   18084c988:	45 0f 2f c2          	comiss xmm8,xmm10
   18084c98c:	72 06                	jb     0x18084c994
   18084c98e:	41 0f 2f f8          	comiss xmm7,xmm8
   18084c992:	73 2d                	jae    0x18084c9c1
   18084c994:	41 0f 28 c0          	movaps xmm0,xmm8
   18084c998:	f3 0f 59 05 5c a9 18 	mulss  xmm0,DWORD PTR [rip+0x218a95c]        # 0x1829d72fc
   18084c99f:	02 
   18084c9a0:	f3 0f 58 05 88 a9 18 	addss  xmm0,DWORD PTR [rip+0x218a988]        # 0x1829d7330
   18084c9a7:	02 
   18084c9a8:	e8 ef f5 08 02       	call   0x1828dbf9c
   18084c9ad:	f3 41 0f 59 c1       	mulss  xmm0,xmm9
   18084c9b2:	f3 44 0f 5c c0       	subss  xmm8,xmm0
   18084c9b7:	f3 45 0f 5f c2       	maxss  xmm8,xmm10
   18084c9bc:	f3 44 0f 5d c7       	minss  xmm8,xmm7
   18084c9c1:	45 0f 2f e0          	comiss xmm12,xmm8
   18084c9c5:	44 0f 28 94 24 90 00 	movaps xmm10,XMMWORD PTR [rsp+0x90]
   18084c9cc:	00 00 
   18084c9ce:	0f 28 bc 24 c0 00 00 	movaps xmm7,XMMWORD PTR [rsp+0xc0]
   18084c9d5:	00 
   18084c9d6:	76 05                	jbe    0x18084c9dd

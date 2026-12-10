
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001808705d0 <.text+0x86f5d0>:
   1808705d0:	40 55                	rex push rbp
   1808705d2:	57                   	push   rdi
   1808705d3:	48 8d 6c 24 b1       	lea    rbp,[rsp-0x4f]
   1808705d8:	48 81 ec e8 00 00 00 	sub    rsp,0xe8
   1808705df:	80 b9 b8 17 00 00 00 	cmp    BYTE PTR [rcx+0x17b8],0x0
   1808705e6:	48 8b f9             	mov    rdi,rcx
   1808705e9:	0f 85 f4 07 00 00    	jne    0x180870de3
   1808705ef:	48 8b 51 10          	mov    rdx,QWORD PTR [rcx+0x10]
   1808705f3:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   1808705f7:	48 89 9c 24 08 01 00 	mov    QWORD PTR [rsp+0x108],rbx
   1808705fe:	00 
   1808705ff:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180870602:	e8 a9 d8 1a 00       	call   0x180a1deb0
   180870607:	48 8d 97 80 18 00 00 	lea    rdx,[rdi+0x1880]
   18087060e:	48 8d 4d 67          	lea    rcx,[rbp+0x67]
   180870612:	e8 79 55 9e ff       	call   0x180255b90
   180870617:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   18087061e:	f3 0f 10 88 b4 0c 00 	movss  xmm1,DWORD PTR [rax+0xcb4]
   180870625:	00 
   180870626:	0f 2f c8             	comiss xmm1,xmm0
   180870629:	0f 87 61 08 00 00    	ja     0x180870e90
   18087062f:	48 8b 9f 68 18 00 00 	mov    rbx,QWORD PTR [rdi+0x1868]
   180870636:	48 81 c3 e0 10 00 00 	add    rbx,0x10e0
   18087063d:	74 21                	je     0x180870660
   18087063f:	48 8b cb             	mov    rcx,rbx
   180870642:	e8 99 cc ce ff       	call   0x18055d2e0
   180870647:	84 c0                	test   al,al
   180870649:	0f 85 41 08 00 00    	jne    0x180870e90
   18087064f:	48 8b cb             	mov    rcx,rbx
   180870652:	e8 99 b1 cd ff       	call   0x18054b7f0
   180870657:	48 85 c0             	test   rax,rax
   18087065a:	0f 85 30 08 00 00    	jne    0x180870e90
   180870660:	48 8b cf             	mov    rcx,rdi
   180870663:	48 89 b4 24 10 01 00 	mov    QWORD PTR [rsp+0x110],rsi
   18087066a:	00 
   18087066b:	e8 30 d1 fb ff       	call   0x18082d7a0
   180870670:	48 85 c0             	test   rax,rax
   180870673:	0f 84 74 07 00 00    	je     0x180870ded
   180870679:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
   18087067d:	48 85 c0             	test   rax,rax
   180870680:	0f 84 67 07 00 00    	je     0x180870ded
   180870686:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
   180870689:	44 8b c2             	mov    r8d,edx
   18087068c:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
   18087068f:	8b ca                	mov    ecx,edx
   180870691:	83 e0 01             	and    eax,0x1
   180870694:	41 c1 e8 0f          	shr    r8d,0xf
   180870698:	44 2b c0             	sub    r8d,eax
   18087069b:	81 e1 ff 7f 00 00    	and    ecx,0x7fff
   1808706a1:	41 c1 e0 0f          	shl    r8d,0xf
   1808706a5:	b8 ff 7f 00 00       	mov    eax,0x7fff
   1808706aa:	83 fa ff             	cmp    edx,0xffffffff
   1808706ad:	0f 45 c1             	cmovne eax,ecx
   1808706b0:	44 0b c0             	or     r8d,eax
   1808706b3:	44 89 87 6c 17 00 00 	mov    DWORD PTR [rdi+0x176c],r8d
   1808706ba:	41 83 f8 ff          	cmp    r8d,0xffffffff
   1808706be:	0f 84 33 07 00 00    	je     0x180870df7
   1808706c4:	48 8b 15 75 fa 18 03 	mov    rdx,QWORD PTR [rip+0x318fa75]        # 0x183a00140
   1808706cb:	48 85 d2             	test   rdx,rdx
   1808706ce:	0f 84 23 07 00 00    	je     0x180870df7
   1808706d4:	41 83 f8 fe          	cmp    r8d,0xfffffffe
   1808706d8:	0f 84 19 07 00 00    	je     0x180870df7
   1808706de:	41 8b c0             	mov    eax,r8d
   1808706e1:	25 ff 7f 00 00       	and    eax,0x7fff
   1808706e6:	8b c8                	mov    ecx,eax
   1808706e8:	48 c1 e8 09          	shr    rax,0x9
   1808706ec:	4c 8b 0c c2          	mov    r9,QWORD PTR [rdx+rax*8]
   1808706f0:	4d 85 c9             	test   r9,r9
   1808706f3:	0f 84 fe 06 00 00    	je     0x180870df7
   1808706f9:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   1808706ff:	48 6b c1 70          	imul   rax,rcx,0x70
   180870703:	49 03 c1             	add    rax,r9
   180870706:	0f 84 eb 06 00 00    	je     0x180870df7
   18087070c:	44 39 40 10          	cmp    DWORD PTR [rax+0x10],r8d
   180870710:	0f 85 e1 06 00 00    	jne    0x180870df7
   180870716:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   18087071d:	48 8d 55 a7          	lea    rdx,[rbp-0x59]
   180870721:	0f 29 b4 24 d0 00 00 	movaps XMMWORD PTR [rsp+0xd0],xmm6
   180870728:	00 
   180870729:	45 33 c9             	xor    r9d,r9d
   18087072c:	0f 29 bc 24 c0 00 00 	movaps XMMWORD PTR [rsp+0xc0],xmm7
   180870733:	00 
   180870734:	45 33 c0             	xor    r8d,r8d
   180870737:	44 0f 29 84 24 b0 00 	movaps XMMWORD PTR [rsp+0xb0],xmm8
   18087073e:	00 00 
   180870740:	44 0f 29 8c 24 a0 00 	movaps XMMWORD PTR [rsp+0xa0],xmm9
   180870747:	00 00 
   180870749:	44 0f 29 94 24 90 00 	movaps XMMWORD PTR [rsp+0x90],xmm10
   180870750:	00 00 
   180870752:	44 0f 29 9c 24 80 00 	movaps XMMWORD PTR [rsp+0x80],xmm11
   180870759:	00 00 
   18087075b:	44 0f 29 64 24 70    	movaps XMMWORD PTR [rsp+0x70],xmm12
   180870761:	44 0f 29 6c 24 60    	movaps XMMWORD PTR [rsp+0x60],xmm13
   180870767:	e8 44 13 32 00       	call   0x180b91ab0
   18087076c:	8b 8f 6c 17 00 00    	mov    ecx,DWORD PTR [rdi+0x176c]
   180870772:	33 f6                	xor    esi,esi
   180870774:	83 f9 ff             	cmp    ecx,0xffffffff
   180870777:	74 4c                	je     0x1808707c5
   180870779:	4c 8b 05 c0 f9 18 03 	mov    r8,QWORD PTR [rip+0x318f9c0]        # 0x183a00140
   180870780:	4d 85 c0             	test   r8,r8
   180870783:	74 40                	je     0x1808707c5
   180870785:	83 f9 fe             	cmp    ecx,0xfffffffe
   180870788:	74 2e                	je     0x1808707b8
   18087078a:	8b c1                	mov    eax,ecx
   18087078c:	25 ff 7f 00 00       	and    eax,0x7fff
   180870791:	8b d0                	mov    edx,eax
   180870793:	48 c1 e8 09          	shr    rax,0x9
   180870797:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   18087079b:	4d 85 c9             	test   r9,r9
   18087079e:	74 18                	je     0x1808707b8
   1808707a0:	81 e2 ff 01 00 00    	and    edx,0x1ff
   1808707a6:	48 6b c2 70          	imul   rax,rdx,0x70
   1808707aa:	49 03 c1             	add    rax,r9
   1808707ad:	74 09                	je     0x1808707b8
   1808707af:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   1808707b2:	48 0f 45 c6          	cmovne rax,rsi
   1808707b6:	eb 03                	jmp    0x1808707bb
   1808707b8:	48 8b c6             	mov    rax,rsi
   1808707bb:	48 85 c0             	test   rax,rax
   1808707be:	74 05                	je     0x1808707c5
   1808707c0:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1808707c3:	eb 03                	jmp    0x1808707c8
   1808707c5:	48 8b ce             	mov    rcx,rsi
   1808707c8:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1808707cb:	4c 8d 45 a7          	lea    r8,[rbp-0x59]
   1808707cf:	41 b1 01             	mov    r9b,0x1
   1808707d2:	48 8d 55 b7          	lea    rdx,[rbp-0x49]
   1808707d6:	ff 90 10 06 00 00    	call   QWORD PTR [rax+0x610]
   1808707dc:	8b 97 6c 17 00 00    	mov    edx,DWORD PTR [rdi+0x176c]
   1808707e2:	f3 0f 10 50 08       	movss  xmm2,DWORD PTR [rax+0x8]
   1808707e7:	f3 0f 10 48 04       	movss  xmm1,DWORD PTR [rax+0x4]
   1808707ec:	f3 0f 10 00          	movss  xmm0,DWORD PTR [rax]
   1808707f0:	f3 0f 5c 55 af       	subss  xmm2,DWORD PTR [rbp-0x51]
   1808707f5:	f3 0f 5c 4d ab       	subss  xmm1,DWORD PTR [rbp-0x55]
   1808707fa:	f3 0f 5c 45 a7       	subss  xmm0,DWORD PTR [rbp-0x59]
   1808707ff:	f3 0f 11 55 9f       	movss  DWORD PTR [rbp-0x61],xmm2
   180870804:	f3 0f 11 4d 9b       	movss  DWORD PTR [rbp-0x65],xmm1
   180870809:	f3 0f 11 45 97       	movss  DWORD PTR [rbp-0x69],xmm0
   18087080e:	83 fa ff             	cmp    edx,0xffffffff
   180870811:	74 4c                	je     0x18087085f
   180870813:	4c 8b 05 26 f9 18 03 	mov    r8,QWORD PTR [rip+0x318f926]        # 0x183a00140
   18087081a:	4d 85 c0             	test   r8,r8
   18087081d:	74 40                	je     0x18087085f
   18087081f:	83 fa fe             	cmp    edx,0xfffffffe
   180870822:	74 2e                	je     0x180870852
   180870824:	8b c2                	mov    eax,edx
   180870826:	25 ff 7f 00 00       	and    eax,0x7fff
   18087082b:	8b c8                	mov    ecx,eax
   18087082d:	48 c1 e8 09          	shr    rax,0x9
   180870831:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   180870835:	4d 85 c9             	test   r9,r9
   180870838:	74 18                	je     0x180870852
   18087083a:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   180870840:	48 6b c1 70          	imul   rax,rcx,0x70
   180870844:	49 03 c1             	add    rax,r9
   180870847:	74 09                	je     0x180870852
   180870849:	39 50 10             	cmp    DWORD PTR [rax+0x10],edx
   18087084c:	48 0f 45 c6          	cmovne rax,rsi
   180870850:	eb 03                	jmp    0x180870855
   180870852:	48 8b c6             	mov    rax,rsi
   180870855:	48 85 c0             	test   rax,rax
   180870858:	74 05                	je     0x18087085f
   18087085a:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18087085d:	eb 03                	jmp    0x180870862
   18087085f:	48 8b ce             	mov    rcx,rsi
   180870862:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180870865:	ff 90 38 05 00 00    	call   QWORD PTR [rax+0x538]
   18087086b:	45 0f 57 e4          	xorps  xmm12,xmm12
   18087086f:	84 c0                	test   al,al
   180870871:	74 3a                	je     0x1808708ad
   180870873:	f3 0f 10 45 97       	movss  xmm0,DWORD PTR [rbp-0x69]
   180870878:	48 8d 4d b7          	lea    rcx,[rbp-0x49]
   18087087c:	48 8b 05 ed 99 42 03 	mov    rax,QWORD PTR [rip+0x34299ed]        # 0x183c9a270
   180870883:	f3 41 0f 58 c4       	addss  xmm0,xmm12
   180870888:	f3 0f 10 4d 9b       	movss  xmm1,DWORD PTR [rbp-0x65]
   18087088d:	f3 41 0f 58 cc       	addss  xmm1,xmm12
   180870892:	f3 0f 11 45 b7       	movss  DWORD PTR [rbp-0x49],xmm0
   180870897:	f3 0f 10 45 9f       	movss  xmm0,DWORD PTR [rbp-0x61]
   18087089c:	f3 0f 58 40 58       	addss  xmm0,DWORD PTR [rax+0x58]
   1808708a1:	f3 0f 11 4d bb       	movss  DWORD PTR [rbp-0x45],xmm1
   1808708a6:	f3 0f 11 45 bf       	movss  DWORD PTR [rbp-0x41],xmm0
   1808708ab:	eb 04                	jmp    0x1808708b1
   1808708ad:	48 8d 4d 97          	lea    rcx,[rbp-0x69]
   1808708b1:	e8 1a f2 4c 01       	call   0x181d3fad0
   1808708b6:	8b 8f 6c 17 00 00    	mov    ecx,DWORD PTR [rdi+0x176c]
   1808708bc:	44 0f 28 c8          	movaps xmm9,xmm0
   1808708c0:	83 f9 ff             	cmp    ecx,0xffffffff
   1808708c3:	74 4c                	je     0x180870911
   1808708c5:	4c 8b 05 74 f8 18 03 	mov    r8,QWORD PTR [rip+0x318f874]        # 0x183a00140
   1808708cc:	4d 85 c0             	test   r8,r8
   1808708cf:	74 40                	je     0x180870911
   1808708d1:	83 f9 fe             	cmp    ecx,0xfffffffe
   1808708d4:	74 2e                	je     0x180870904
   1808708d6:	8b c1                	mov    eax,ecx
   1808708d8:	25 ff 7f 00 00       	and    eax,0x7fff
   1808708dd:	8b d0                	mov    edx,eax
   1808708df:	48 c1 e8 09          	shr    rax,0x9
   1808708e3:	4d 8b 0c c0          	mov    r9,QWORD PTR [r8+rax*8]
   1808708e7:	4d 85 c9             	test   r9,r9
   1808708ea:	74 18                	je     0x180870904
   1808708ec:	81 e2 ff 01 00 00    	and    edx,0x1ff
   1808708f2:	48 6b c2 70          	imul   rax,rdx,0x70
   1808708f6:	49 03 c1             	add    rax,r9
   1808708f9:	74 09                	je     0x180870904
   1808708fb:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   1808708fe:	48 0f 45 c6          	cmovne rax,rsi
   180870902:	eb 03                	jmp    0x180870907
   180870904:	48 8b c6             	mov    rax,rsi
   180870907:	48 85 c0             	test   rax,rax
   18087090a:	74 05                	je     0x180870911
   18087090c:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   18087090f:	eb 03                	jmp    0x180870914
   180870911:	48 8b ce             	mov    rcx,rsi
   180870914:	e8 77 8b 5c 00       	call   0x180e39490
   180870919:	48 8b cf             	mov    rcx,rdi
   18087091c:	48 8b d8             	mov    rbx,rax
   18087091f:	e8 6c 8b 5c 00       	call   0x180e39490
   180870924:	f3 0f 10 53 08       	movss  xmm2,DWORD PTR [rbx+0x8]
   180870929:	48 8d 4d b7          	lea    rcx,[rbp-0x49]
   18087092d:	f3 0f 10 4b 04       	movss  xmm1,DWORD PTR [rbx+0x4]
   180870932:	f3 0f 10 03          	movss  xmm0,DWORD PTR [rbx]
   180870936:	f3 0f 5c 50 08       	subss  xmm2,DWORD PTR [rax+0x8]
   18087093b:	f3 0f 5c 48 04       	subss  xmm1,DWORD PTR [rax+0x4]
   180870940:	f3 0f 5c 00          	subss  xmm0,DWORD PTR [rax]
   180870944:	f3 0f 11 55 bf       	movss  DWORD PTR [rbp-0x41],xmm2
   180870949:	f3 0f 11 4d bb       	movss  DWORD PTR [rbp-0x45],xmm1
   18087094e:	f3 0f 11 45 b7       	movss  DWORD PTR [rbp-0x49],xmm0
   180870953:	e8 98 f2 4c 01       	call   0x181d3fbf0
   180870958:	f3 44 0f 10 af 4c 17 	movss  xmm13,DWORD PTR [rdi+0x174c]
   18087095f:	00 00 
   180870961:	44 0f 28 c0          	movaps xmm8,xmm0
   180870965:	f3 0f 10 87 40 17 00 	movss  xmm0,DWORD PTR [rdi+0x1740]
   18087096c:	00 
   18087096d:	41 0f 2e c5          	ucomiss xmm0,xmm13
   180870971:	f3 44 0f 10 15 d6 ad 	movss  xmm10,DWORD PTR [rip+0x218add6]        # 0x1829fb750
   180870978:	18 02 
   18087097a:	0f 8a c7 00 00 00    	jp     0x180870a47
   180870980:	0f 85 c1 00 00 00    	jne    0x180870a47
   180870986:	f3 0f 10 87 44 17 00 	movss  xmm0,DWORD PTR [rdi+0x1744]
   18087098d:	00 
   18087098e:	0f 2e 87 50 17 00 00 	ucomiss xmm0,DWORD PTR [rdi+0x1750]
   180870995:	0f 8a ac 00 00 00    	jp     0x180870a47
   18087099b:	0f 85 a6 00 00 00    	jne    0x180870a47
   1808709a1:	f3 0f 10 87 48 17 00 	movss  xmm0,DWORD PTR [rdi+0x1748]
   1808709a8:	00 
   1808709a9:	0f 2e 87 54 17 00 00 	ucomiss xmm0,DWORD PTR [rdi+0x1754]
   1808709b0:	0f 8a 91 00 00 00    	jp     0x180870a47
   1808709b6:	0f 85 8b 00 00 00    	jne    0x180870a47
   1808709bc:	48 8b 05 8d 98 42 03 	mov    rax,QWORD PTR [rip+0x342988d]        # 0x183c9a250
   1808709c3:	f3 0f 10 70 58       	movss  xmm6,DWORD PTR [rax+0x58]
   1808709c8:	0f 28 fe             	movaps xmm7,xmm6
   1808709cb:	0f 28 ce             	movaps xmm1,xmm6
   1808709ce:	41 0f 57 fa          	xorps  xmm7,xmm10
   1808709d2:	0f 28 c7             	movaps xmm0,xmm7
   1808709d5:	ff 15 55 68 15 02    	call   QWORD PTR [rip+0x2156855]        # 0x1829c7230
   1808709db:	f3 0f 11 87 44 17 00 	movss  DWORD PTR [rdi+0x1744],xmm0
   1808709e2:	00 
   1808709e3:	0f 28 ce             	movaps xmm1,xmm6
   1808709e6:	0f 28 c7             	movaps xmm0,xmm7
   1808709e9:	ff 15 41 68 15 02    	call   QWORD PTR [rip+0x2156841]        # 0x1829c7230
   1808709ef:	f3 0f 11 87 40 17 00 	movss  DWORD PTR [rdi+0x1740],xmm0
   1808709f6:	00 
   1808709f7:	48 8b 05 62 98 42 03 	mov    rax,QWORD PTR [rip+0x3429862]        # 0x183c9a260
   1808709fe:	f3 0f 10 8f 50 17 00 	movss  xmm1,DWORD PTR [rdi+0x1750]
   180870a05:	00 
   180870a06:	f3 0f 10 87 44 17 00 	movss  xmm0,DWORD PTR [rdi+0x1744]
   180870a0d:	00 
   180870a0e:	f3 0f 10 70 58       	movss  xmm6,DWORD PTR [rax+0x58]
   180870a13:	0f 28 d6             	movaps xmm2,xmm6
   180870a16:	e8 85 ba d7 01       	call   0x1825ec4a0
   180870a1b:	f3 0f 11 87 50 17 00 	movss  DWORD PTR [rdi+0x1750],xmm0
   180870a22:	00 
   180870a23:	0f 28 d6             	movaps xmm2,xmm6
   180870a26:	f3 0f 10 8f 4c 17 00 	movss  xmm1,DWORD PTR [rdi+0x174c]
   180870a2d:	00 
   180870a2e:	f3 0f 10 87 40 17 00 	movss  xmm0,DWORD PTR [rdi+0x1740]
   180870a35:	00 
   180870a36:	e8 65 ba d7 01       	call   0x1825ec4a0
   180870a3b:	f3 0f 11 87 4c 17 00 	movss  DWORD PTR [rdi+0x174c],xmm0
   180870a42:	00 
   180870a43:	44 0f 28 e8          	movaps xmm13,xmm0
   180870a47:	f3 0f 10 8f b4 17 00 	movss  xmm1,DWORD PTR [rdi+0x17b4]
   180870a4e:	00 
   180870a4f:	41 0f 28 d9          	movaps xmm3,xmm9
   180870a53:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   180870a5a:	f3 0f 5c d9          	subss  xmm3,xmm1
   180870a5e:	f3 0f 10 90 4c 03 00 	movss  xmm2,DWORD PTR [rax+0x34c]
   180870a65:	00 
   180870a66:	0f 2f da             	comiss xmm3,xmm2
   180870a69:	76 06                	jbe    0x180870a71
   180870a6b:	f3 0f 58 ca          	addss  xmm1,xmm2
   180870a6f:	eb 16                	jmp    0x180870a87
   180870a71:	0f 28 c2             	movaps xmm0,xmm2
   180870a74:	41 0f 57 c2          	xorps  xmm0,xmm10
   180870a78:	0f 2f c3             	comiss xmm0,xmm3
   180870a7b:	76 06                	jbe    0x180870a83
   180870a7d:	f3 0f 5c ca          	subss  xmm1,xmm2
   180870a81:	eb 04                	jmp    0x180870a87
   180870a83:	41 0f 28 c9          	movaps xmm1,xmm9
   180870a87:	f3 44 0f 10 15 40 ac 	movss  xmm10,DWORD PTR [rip+0x218ac40]        # 0x1829fb6d0
   180870a8e:	18 02 
   180870a90:	f3 44 0f 58 e9       	addss  xmm13,xmm1
   180870a95:	f3 44 0f 10 0d ee ab 	movss  xmm9,DWORD PTR [rip+0x218abee]        # 0x1829fb68c
   180870a9c:	18 02 
   180870a9e:	f3 0f 10 3d de ab 18 	movss  xmm7,DWORD PTR [rip+0x218abde]        # 0x1829fb684
   180870aa5:	02 
   180870aa6:	f3 0f 11 8f b4 17 00 	movss  DWORD PTR [rdi+0x17b4],xmm1
   180870aad:	00 
   180870aae:	f3 0f 10 b7 ac 17 00 	movss  xmm6,DWORD PTR [rdi+0x17ac]
   180870ab5:	00 
   180870ab6:	41 0f 2f f2          	comiss xmm6,xmm10
   180870aba:	f3 44 0f 58 87 50 17 	addss  xmm8,DWORD PTR [rdi+0x1750]
   180870ac1:	00 00 
   180870ac3:	f3 44 0f 10 98 4c 03 	movss  xmm11,DWORD PTR [rax+0x34c]
   180870aca:	00 00 
   180870acc:	72 05                	jb     0x180870ad3
   180870ace:	0f 2f fe             	comiss xmm7,xmm6
   180870ad1:	73 2a                	jae    0x180870afd
   180870ad3:	0f 28 c6             	movaps xmm0,xmm6
   180870ad6:	f3 0f 59 05 ce aa 18 	mulss  xmm0,DWORD PTR [rip+0x218aace]        # 0x1829fb5ac
   180870add:	02 
   180870ade:	f3 0f 58 05 fa aa 18 	addss  xmm0,DWORD PTR [rip+0x218aafa]        # 0x1829fb5e0
   180870ae5:	02 
   180870ae6:	e8 21 f1 08 02       	call   0x1828ffc0c
   180870aeb:	f3 41 0f 59 c1       	mulss  xmm0,xmm9
   180870af0:	f3 0f 5c f0          	subss  xmm6,xmm0
   180870af4:	f3 41 0f 5f f2       	maxss  xmm6,xmm10
   180870af9:	f3 0f 5d f7          	minss  xmm6,xmm7
   180870afd:	44 0f 2f e6          	comiss xmm12,xmm6
   180870b01:	76 05                	jbe    0x180870b08
   180870b03:	f3 41 0f 58 f1       	addss  xmm6,xmm9
   180870b08:	45 0f 2f c2          	comiss xmm8,xmm10
   180870b0c:	72 06                	jb     0x180870b14
   180870b0e:	41 0f 2f f8          	comiss xmm7,xmm8
   180870b12:	73 2d                	jae    0x180870b41
   180870b14:	41 0f 28 c0          	movaps xmm0,xmm8
   180870b18:	f3 0f 59 05 8c aa 18 	mulss  xmm0,DWORD PTR [rip+0x218aa8c]        # 0x1829fb5ac
   180870b1f:	02 
   180870b20:	f3 0f 58 05 b8 aa 18 	addss  xmm0,DWORD PTR [rip+0x218aab8]        # 0x1829fb5e0
   180870b27:	02 
   180870b28:	e8 df f0 08 02       	call   0x1828ffc0c
   180870b2d:	f3 41 0f 59 c1       	mulss  xmm0,xmm9
   180870b32:	f3 44 0f 5c c0       	subss  xmm8,xmm0
   180870b37:	f3 45 0f 5f c2       	maxss  xmm8,xmm10
   180870b3c:	f3 44 0f 5d c7       	minss  xmm8,xmm7
   180870b41:	45 0f 2f e0          	comiss xmm12,xmm8
   180870b45:	44 0f 28 94 24 90 00 	movaps xmm10,XMMWORD PTR [rsp+0x90]
   180870b4c:	00 00 
   180870b4e:	0f 28 bc 24 c0 00 00 	movaps xmm7,XMMWORD PTR [rsp+0xc0]
   180870b55:	00 
   180870b56:	76 05                	jbe    0x180870b5d
   180870b58:	f3 45 0f 58 c1       	addss  xmm8,xmm9
   180870b5d:	48 8b cf             	mov    rcx,rdi
   180870b60:	e8 0b fb dd ff       	call   0x180650670
   180870b65:	f3 44 0f 59 1d ca aa 	mulss  xmm11,DWORD PTR [rip+0x218aaca]        # 0x1829fb638
   180870b6c:	18 02 
   180870b6e:	0f 28 d8             	movaps xmm3,xmm0
   180870b71:	41 0f 28 d0          	movaps xmm2,xmm8
   180870b75:	0f 28 ce             	movaps xmm1,xmm6
   180870b78:	41 0f 28 c3          	movaps xmm0,xmm11
   180870b7c:	e8 6f de f9 ff       	call   0x18080e9f0
   180870b81:	44 0f 28 9c 24 80 00 	movaps xmm11,XMMWORD PTR [rsp+0x80]
   180870b88:	00 00 
   180870b8a:	44 0f 28 8c 24 a0 00 	movaps xmm9,XMMWORD PTR [rsp+0xa0]
   180870b91:	00 00 
   180870b93:	44 0f 28 84 24 b0 00 	movaps xmm8,XMMWORD PTR [rsp+0xb0]
   180870b9a:	00 00 
   180870b9c:	0f 2e c6             	ucomiss xmm0,xmm6
   180870b9f:	0f 28 b4 24 d0 00 00 	movaps xmm6,XMMWORD PTR [rsp+0xd0]
   180870ba6:	00 
   180870ba7:	7a 02                	jp     0x180870bab
   180870ba9:	74 08                	je     0x180870bb3
   180870bab:	f3 0f 11 87 ac 17 00 	movss  DWORD PTR [rdi+0x17ac],xmm0
   180870bb2:	00 
   180870bb3:	f3 44 0f 11 af a8 17 	movss  DWORD PTR [rdi+0x17a8],xmm13
   180870bba:	00 00 
   180870bbc:	8b 8f 6c 17 00 00    	mov    ecx,DWORD PTR [rdi+0x176c]
   180870bc2:	44 0f 28 6c 24 60    	movaps xmm13,XMMWORD PTR [rsp+0x60]
   180870bc8:	83 f9 ff             	cmp    ecx,0xffffffff
   180870bcb:	0f 84 fc 01 00 00    	je     0x180870dcd
   180870bd1:	4c 8b 0d 68 f5 18 03 	mov    r9,QWORD PTR [rip+0x318f568]        # 0x183a00140
   180870bd8:	4d 85 c9             	test   r9,r9
   180870bdb:	0f 84 ec 01 00 00    	je     0x180870dcd
   180870be1:	83 f9 fe             	cmp    ecx,0xfffffffe
   180870be4:	0f 84 e3 01 00 00    	je     0x180870dcd
   180870bea:	44 8b c1             	mov    r8d,ecx
   180870bed:	41 81 e0 ff 7f 00 00 	and    r8d,0x7fff
   180870bf4:	41 8b c0             	mov    eax,r8d
   180870bf7:	48 c1 e8 09          	shr    rax,0x9
   180870bfb:	41 8b d0             	mov    edx,r8d
   180870bfe:	4d 8b 14 c1          	mov    r10,QWORD PTR [r9+rax*8]
   180870c02:	4d 85 d2             	test   r10,r10
   180870c05:	0f 84 c2 01 00 00    	je     0x180870dcd
   180870c0b:	81 e2 ff 01 00 00    	and    edx,0x1ff
   180870c11:	48 6b c2 70          	imul   rax,rdx,0x70
   180870c15:	49 03 c2             	add    rax,r10
   180870c18:	0f 84 af 01 00 00    	je     0x180870dcd
   180870c1e:	39 48 10             	cmp    DWORD PTR [rax+0x10],ecx
   180870c21:	0f 85 a6 01 00 00    	jne    0x180870dcd
   180870c27:	f6 87 30 17 00 00 01 	test   BYTE PTR [rdi+0x1730],0x1
   180870c2e:	0f 84 99 01 00 00    	je     0x180870dcd
   180870c34:	41 8b c8             	mov    ecx,r8d
   180870c37:	81 e1 ff 01 00 00    	and    ecx,0x1ff
   180870c3d:	41 8b c0             	mov    eax,r8d
   180870c40:	48 6b c9 70          	imul   rcx,rcx,0x70
   180870c44:	48 c1 e8 09          	shr    rax,0x9
   180870c48:	4c 89 b4 24 e0 00 00 	mov    QWORD PTR [rsp+0xe0],r14
   180870c4f:	00 
   180870c50:	45 32 f6             	xor    r14b,r14b
   180870c53:	49 03 0c c1          	add    rcx,QWORD PTR [r9+rax*8]
   180870c57:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   180870c5a:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180870c5d:	ff 90 38 05 00 00    	call   QWORD PTR [rax+0x538]
   180870c63:	84 c0                	test   al,al
   180870c65:	0f 84 bc 00 00 00    	je     0x180870d27
   180870c6b:	8b 97 6c 17 00 00    	mov    edx,DWORD PTR [rdi+0x176c]
   180870c71:	83 fa ff             	cmp    edx,0xffffffff
   180870c74:	74 71                	je     0x180870ce7
   180870c76:	48 8b 0d c3 f4 18 03 	mov    rcx,QWORD PTR [rip+0x318f4c3]        # 0x183a00140
   180870c7d:	48 85 c9             	test   rcx,rcx
   180870c80:	74 65                	je     0x180870ce7
   180870c82:	83 fa fe             	cmp    edx,0xfffffffe
   180870c85:	74 30                	je     0x180870cb7
   180870c87:	8b c2                	mov    eax,edx
   180870c89:	25 ff 7f 00 00       	and    eax,0x7fff
   180870c8e:	44 8b c0             	mov    r8d,eax
   180870c91:	48 c1 e8 09          	shr    rax,0x9
   180870c95:	4c 8b 0c c1          	mov    r9,QWORD PTR [rcx+rax*8]
   180870c99:	4d 85 c9             	test   r9,r9
   180870c9c:	74 19                	je     0x180870cb7
   180870c9e:	41 81 e0 ff 01 00 00 	and    r8d,0x1ff
   180870ca5:	49 6b c0 70          	imul   rax,r8,0x70
   180870ca9:	49 03 c1             	add    rax,r9
   180870cac:	74 09                	je     0x180870cb7
   180870cae:	39 50 10             	cmp    DWORD PTR [rax+0x10],edx
   180870cb1:	48 0f 45 c6          	cmovne rax,rsi
   180870cb5:	eb 03                	jmp    0x180870cba
   180870cb7:	48 8b c6             	mov    rax,rsi
   180870cba:	48 85 c0             	test   rax,rax
   180870cbd:	74 28                	je     0x180870ce7
   180870cbf:	48 8b 18             	mov    rbx,QWORD PTR [rax]
   180870cc2:	48 85 db             	test   rbx,rbx
   180870cc5:	74 20                	je     0x180870ce7
   180870cc7:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180870cca:	48 8b cb             	mov    rcx,rbx
   180870ccd:	ff 90 38 05 00 00    	call   QWORD PTR [rax+0x538]
   180870cd3:	84 c0                	test   al,al
   180870cd5:	74 10                	je     0x180870ce7
   180870cd7:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   180870cda:	48 8b cb             	mov    rcx,rbx
   180870cdd:	ff 90 d8 0c 00 00    	call   QWORD PTR [rax+0xcd8]
   180870ce3:	84 c0                	test   al,al
   180870ce5:	74 03                	je     0x180870cea
   180870ce7:	48 8b de             	mov    rbx,rsi
   180870cea:	48 39 b3 00 1f 00 00 	cmp    QWORD PTR [rbx+0x1f00],rsi
   180870cf1:	75 34                	jne    0x180870d27
   180870cf3:	48 8b 87 70 18 00 00 	mov    rax,QWORD PTR [rdi+0x1870]
   180870cfa:	0f 57 c0             	xorps  xmm0,xmm0
   180870cfd:	f3 0f 10 0d ff a8 18 	movss  xmm1,DWORD PTR [rip+0x218a8ff]        # 0x1829fb604
   180870d04:	02 
   180870d05:	48 8b 98 98 4b 00 00 	mov    rbx,QWORD PTR [rax+0x4b98]
   180870d0c:	ff 15 1e 65 15 02    	call   QWORD PTR [rip+0x215651e]        # 0x1829c7230
   180870d12:	f3 0f 10 4b 48       	movss  xmm1,DWORD PTR [rbx+0x48]
   180870d17:	b8 01 00 00 00       	mov    eax,0x1
   180870d1c:	0f 2f c8             	comiss xmm1,xmm0
   180870d1f:	45 0f b6 f6          	movzx  r14d,r14b
   180870d23:	44 0f 47 f0          	cmova  r14d,eax
   180870d27:	8b 97 6c 17 00 00    	mov    edx,DWORD PTR [rdi+0x176c]
   180870d2d:	83 fa ff             	cmp    edx,0xffffffff
   180870d30:	74 4c                	je     0x180870d7e
   180870d32:	48 8b 0d 07 f4 18 03 	mov    rcx,QWORD PTR [rip+0x318f407]        # 0x183a00140
   180870d39:	48 85 c9             	test   rcx,rcx
   180870d3c:	74 40                	je     0x180870d7e
   180870d3e:	83 fa fe             	cmp    edx,0xfffffffe
   180870d41:	74 30                	je     0x180870d73
   180870d43:	8b c2                	mov    eax,edx
   180870d45:	25 ff 7f 00 00       	and    eax,0x7fff
   180870d4a:	44 8b c0             	mov    r8d,eax
   180870d4d:	48 c1 e8 09          	shr    rax,0x9
   180870d51:	4c 8b 0c c1          	mov    r9,QWORD PTR [rcx+rax*8]
   180870d55:	4d 85 c9             	test   r9,r9
   180870d58:	74 19                	je     0x180870d73
   180870d5a:	41 81 e0 ff 01 00 00 	and    r8d,0x1ff
   180870d61:	49 6b c0 70          	imul   rax,r8,0x70
   180870d65:	49 03 c1             	add    rax,r9
   180870d68:	74 09                	je     0x180870d73
   180870d6a:	39 50 10             	cmp    DWORD PTR [rax+0x10],edx
   180870d6d:	48 0f 45 c6          	cmovne rax,rsi
   180870d71:	eb 03                	jmp    0x180870d76
   180870d73:	48 8b c6             	mov    rax,rsi
   180870d76:	48 85 c0             	test   rax,rax
   180870d79:	74 03                	je     0x180870d7e
   180870d7b:	48 8b 30             	mov    rsi,QWORD PTR [rax]
   180870d7e:	f2 0f 10 87 a8 17 00 	movsd  xmm0,QWORD PTR [rdi+0x17a8]
   180870d85:	00 
   180870d86:	4c 8d 45 b7          	lea    r8,[rbp-0x49]
   180870d8a:	8b 87 b0 17 00 00    	mov    eax,DWORD PTR [rdi+0x17b0]
   180870d90:	48 8d 55 a7          	lea    rdx,[rbp-0x59]
   180870d94:	48 8b 8f 70 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1870]
   180870d9b:	4c 8b ce             	mov    r9,rsi
   180870d9e:	f2 0f 11 45 b7       	movsd  QWORD PTR [rbp-0x49],xmm0
   180870da3:	89 45 bf             	mov    DWORD PTR [rbp-0x41],eax
   180870da6:	44 88 74 24 20       	mov    BYTE PTR [rsp+0x20],r14b
   180870dab:	e8 a0 c2 fb ff       	call   0x18082d050
   180870db0:	4c 8b b4 24 e0 00 00 	mov    r14,QWORD PTR [rsp+0xe0]
   180870db7:	00 
   180870db8:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
   180870dbc:	f2 0f 11 87 a8 17 00 	movsd  QWORD PTR [rdi+0x17a8],xmm0
   180870dc3:	00 
   180870dc4:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
   180870dc7:	89 87 b0 17 00 00    	mov    DWORD PTR [rdi+0x17b0],eax
   180870dcd:	44 0f 28 64 24 70    	movaps xmm12,XMMWORD PTR [rsp+0x70]
   180870dd3:	48 8b b4 24 10 01 00 	mov    rsi,QWORD PTR [rsp+0x110]
   180870dda:	00 
   180870ddb:	48 8b 9c 24 08 01 00 	mov    rbx,QWORD PTR [rsp+0x108]
   180870de2:	00 
   180870de3:	48 81 c4 e8 00 00 00 	add    rsp,0xe8
   180870dea:	5f                   	pop    rdi
   180870deb:	5d                   	pop    rbp
   180870dec:	c3                   	ret
   180870ded:	c7 87 6c 17 00 00 ff 	mov    DWORD PTR [rdi+0x176c],0xffffffff
   180870df4:	ff ff ff 
   180870df7:	48 8b 9f f8 0e 00 00 	mov    rbx,QWORD PTR [rdi+0xef8]
   180870dfe:	33 d2                	xor    edx,edx
   180870e00:	48 8b cb             	mov    rcx,rbx
   180870e03:	e8 d8 06 de ff       	call   0x1806514e0
   180870e08:	85 c0                	test   eax,eax
   180870e0a:	79 04                	jns    0x180870e10
   180870e0c:	33 f6                	xor    esi,esi
   180870e0e:	eb 0f                	jmp    0x180870e1f
   180870e10:	48 63 c8             	movsxd rcx,eax
   180870e13:	48 8b 43 70          	mov    rax,QWORD PTR [rbx+0x70]
   180870e17:	48 c1 e1 05          	shl    rcx,0x5
   180870e1b:	48 8b 34 01          	mov    rsi,QWORD PTR [rcx+rax*1]
   180870e1f:	f2 0f 10 46 20       	movsd  xmm0,QWORD PTR [rsi+0x20]
   180870e24:	48 8d 4d b7          	lea    rcx,[rbp-0x49]
   180870e28:	f2 0f 11 45 b7       	movsd  QWORD PTR [rbp-0x49],xmm0
   180870e2d:	8b 46 28             	mov    eax,DWORD PTR [rsi+0x28]
   180870e30:	89 45 bf             	mov    DWORD PTR [rbp-0x41],eax
   180870e33:	e8 b8 ed 4c 01       	call   0x181d3fbf0
   180870e38:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   180870e3f:	f3 0f 10 8f ac 17 00 	movss  xmm1,DWORD PTR [rdi+0x17ac]
   180870e46:	00 
   180870e47:	f3 0f 10 90 4c 03 00 	movss  xmm2,DWORD PTR [rax+0x34c]
   180870e4e:	00 
   180870e4f:	e8 4c b6 d7 01       	call   0x1825ec4a0
   180870e54:	f3 0f 11 87 ac 17 00 	movss  DWORD PTR [rdi+0x17ac],xmm0
   180870e5b:	00 
   180870e5c:	0f 57 c0             	xorps  xmm0,xmm0
   180870e5f:	48 8b 87 20 03 00 00 	mov    rax,QWORD PTR [rdi+0x320]
   180870e66:	f3 0f 10 8f a8 17 00 	movss  xmm1,DWORD PTR [rdi+0x17a8]
   180870e6d:	00 
   180870e6e:	f3 0f 10 90 4c 03 00 	movss  xmm2,DWORD PTR [rax+0x34c]
   180870e75:	00 
   180870e76:	e8 25 b6 d7 01       	call   0x1825ec4a0
   180870e7b:	f3 0f 11 87 b4 17 00 	movss  DWORD PTR [rdi+0x17b4],xmm0
   180870e82:	00 
   180870e83:	f3 0f 11 87 a8 17 00 	movss  DWORD PTR [rdi+0x17a8],xmm0
   180870e8a:	00 
   180870e8b:	e9 43 ff ff ff       	jmp    0x180870dd3
   180870e90:	44 0f b7 87 92 18 00 	movzx  r8d,WORD PTR [rdi+0x1892]
   180870e97:	00 
   180870e98:	48 8d 55 b7          	lea    rdx,[rbp-0x49]
   180870e9c:	48 8b cf             	mov    rcx,rdi
   180870e9f:	e8 4c 54 fb ff       	call   0x1808262f0
   180870ea4:	48 8b 9c 24 08 01 00 	mov    rbx,QWORD PTR [rsp+0x108]
   180870eab:	00 
   180870eac:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
   180870eb0:	f2 0f 11 87 a8 17 00 	movsd  QWORD PTR [rdi+0x17a8],xmm0
   180870eb7:	00 
   180870eb8:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
   180870ebb:	89 87 b0 17 00 00    	mov    DWORD PTR [rdi+0x17b0],eax
   180870ec1:	8b 87 a8 17 00 00    	mov    eax,DWORD PTR [rdi+0x17a8]
   180870ec7:	89 87 b4 17 00 00    	mov    DWORD PTR [rdi+0x17b4],eax
   180870ecd:	48 81 c4 e8 00 00 00 	add    rsp,0xe8
   180870ed4:	5f                   	pop    rdi
   180870ed5:	5d                   	pop    rbp
   180870ed6:	c3                   	ret


bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d33610 <.text+0xd32610>:
   180d33610:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   180d33615:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
   180d3361a:	48 89 7c 24 18       	mov    QWORD PTR [rsp+0x18],rdi
   180d3361f:	4c 89 64 24 20       	mov    QWORD PTR [rsp+0x20],r12
   180d33624:	55                   	push   rbp
   180d33625:	41 56                	push   r14
   180d33627:	41 57                	push   r15
   180d33629:	48 8b ec             	mov    rbp,rsp
   180d3362c:	48 81 ec 80 00 00 00 	sub    rsp,0x80
   180d33633:	48 8b f9             	mov    rdi,rcx
   180d33636:	48 c7 45 a8 08 07 00 	mov    QWORD PTR [rbp-0x58],0x708
   180d3363d:	00 
   180d3363e:	4c 8d 3d fb 15 ef 01 	lea    r15,[rip+0x1ef15fb]        # 0x182c24c40
   180d33645:	4c 89 7d a0          	mov    QWORD PTR [rbp-0x60],r15
   180d33649:	4c 8d 25 40 0b e2 01 	lea    r12,[rip+0x1e20b40]        # 0x182b54190
   180d33650:	0f 10 45 a0          	movups xmm0,XMMWORD PTR [rbp-0x60]
   180d33654:	4c 89 65 b0          	mov    QWORD PTR [rbp-0x50],r12
   180d33658:	4c 8d 45 c0          	lea    r8,[rbp-0x40]
   180d3365c:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
   180d33661:	48 8d 15 70 37 a0 02 	lea    rdx,[rip+0x2a03770]        # 0x183736dd8
   180d33668:	48 8d 0d 49 18 ef 01 	lea    rcx,[rip+0x1ef1849]        # 0x182c24eb8
   180d3366f:	0f 29 45 c0          	movaps XMMWORD PTR [rbp-0x40],xmm0
   180d33673:	f2 0f 11 4d d0       	movsd  QWORD PTR [rbp-0x30],xmm1
   180d33678:	ff 15 92 fb c6 01    	call   QWORD PTR [rip+0x1c6fb92]        # 0x1829a3210
   180d3367e:	ba 14 00 00 00       	mov    edx,0x14
   180d33683:	48 8b cf             	mov    rcx,rdi
   180d33686:	48 8b d8             	mov    rbx,rax
   180d33689:	e8 62 cc 0e 00       	call   0x180e202f0
   180d3368e:	84 c0                	test   al,al
   180d33690:	75 33                	jne    0x180d336c5
   180d33692:	ba 1f 00 00 00       	mov    edx,0x1f
   180d33697:	48 8b cf             	mov    rcx,rdi
   180d3369a:	e8 51 cc 0e 00       	call   0x180e202f0
   180d3369f:	84 c0                	test   al,al
   180d336a1:	75 22                	jne    0x180d336c5
   180d336a3:	ba 51 00 00 00       	mov    edx,0x51
   180d336a8:	48 8b cf             	mov    rcx,rdi
   180d336ab:	e8 40 cc 0e 00       	call   0x180e202f0
   180d336b0:	84 c0                	test   al,al
   180d336b2:	75 11                	jne    0x180d336c5
   180d336b4:	ba 5e 01 00 00       	mov    edx,0x15e
   180d336b9:	48 8b cf             	mov    rcx,rdi
   180d336bc:	e8 2f cc 0e 00       	call   0x180e202f0
   180d336c1:	84 c0                	test   al,al
   180d336c3:	74 38                	je     0x180d336fd
   180d336c5:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d336c8:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   180d336cc:	8b 15 62 35 a0 02    	mov    edx,DWORD PTR [rip+0x2a03562]        # 0x183736c34
   180d336d2:	48 8b cf             	mov    rcx,rdi
   180d336d5:	48 c7 45 a8 0c 07 00 	mov    QWORD PTR [rbp-0x58],0x70c
   180d336dc:	00 
   180d336dd:	4c 89 7d a0          	mov    QWORD PTR [rbp-0x60],r15
   180d336e1:	0f 10 45 a0          	movups xmm0,XMMWORD PTR [rbp-0x60]
   180d336e5:	4c 89 65 b0          	mov    QWORD PTR [rbp-0x50],r12
   180d336e9:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
   180d336ee:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   180d336f2:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   180d336f7:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   180d336fd:	ba 0d 00 00 00       	mov    edx,0xd
   180d33702:	48 8b cf             	mov    rcx,rdi
   180d33705:	e8 e6 cb 0e 00       	call   0x180e202f0
   180d3370a:	84 c0                	test   al,al
   180d3370c:	74 38                	je     0x180d33746
   180d3370e:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d33711:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   180d33715:	8b 15 25 35 a0 02    	mov    edx,DWORD PTR [rip+0x2a03525]        # 0x183736c40
   180d3371b:	48 8b cf             	mov    rcx,rdi
   180d3371e:	48 c7 45 a8 11 07 00 	mov    QWORD PTR [rbp-0x58],0x711
   180d33725:	00 
   180d33726:	4c 89 7d a0          	mov    QWORD PTR [rbp-0x60],r15
   180d3372a:	0f 10 45 a0          	movups xmm0,XMMWORD PTR [rbp-0x60]
   180d3372e:	4c 89 65 b0          	mov    QWORD PTR [rbp-0x50],r12
   180d33732:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
   180d33737:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   180d3373b:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   180d33740:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   180d33746:	48 8d 8f 48 11 00 00 	lea    rcx,[rdi+0x1148]
   180d3374d:	e8 1e 01 81 ff       	call   0x180543870
   180d33752:	48 85 c0             	test   rax,rax
   180d33755:	74 38                	je     0x180d3378f
   180d33757:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d3375a:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   180d3375e:	8b 15 e0 34 a0 02    	mov    edx,DWORD PTR [rip+0x2a034e0]        # 0x183736c44
   180d33764:	48 8b cf             	mov    rcx,rdi
   180d33767:	48 c7 45 a8 16 07 00 	mov    QWORD PTR [rbp-0x58],0x716
   180d3376e:	00 
   180d3376f:	4c 89 7d a0          	mov    QWORD PTR [rbp-0x60],r15
   180d33773:	0f 10 45 a0          	movups xmm0,XMMWORD PTR [rbp-0x60]
   180d33777:	4c 89 65 b0          	mov    QWORD PTR [rbp-0x50],r12
   180d3377b:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
   180d33780:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   180d33784:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   180d33789:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   180d3378f:	ba 0e 00 00 00       	mov    edx,0xe
   180d33794:	48 8b cf             	mov    rcx,rdi
   180d33797:	e8 54 cb 0e 00       	call   0x180e202f0
   180d3379c:	84 c0                	test   al,al
   180d3379e:	74 38                	je     0x180d337d8
   180d337a0:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d337a3:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   180d337a7:	8b 15 9f 34 a0 02    	mov    edx,DWORD PTR [rip+0x2a0349f]        # 0x183736c4c
   180d337ad:	48 8b cf             	mov    rcx,rdi
   180d337b0:	48 c7 45 a8 1b 07 00 	mov    QWORD PTR [rbp-0x58],0x71b
   180d337b7:	00 
   180d337b8:	4c 89 7d a0          	mov    QWORD PTR [rbp-0x60],r15
   180d337bc:	0f 10 45 a0          	movups xmm0,XMMWORD PTR [rbp-0x60]
   180d337c0:	4c 89 65 b0          	mov    QWORD PTR [rbp-0x50],r12
   180d337c4:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
   180d337c9:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   180d337cd:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   180d337d2:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   180d337d8:	ba 64 00 00 00       	mov    edx,0x64
   180d337dd:	48 8b cf             	mov    rcx,rdi
   180d337e0:	e8 0b cb 0e 00       	call   0x180e202f0
   180d337e5:	84 c0                	test   al,al
   180d337e7:	74 38                	je     0x180d33821
   180d337e9:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d337ec:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   180d337f0:	8b 15 42 34 a0 02    	mov    edx,DWORD PTR [rip+0x2a03442]        # 0x183736c38
   180d337f6:	48 8b cf             	mov    rcx,rdi
   180d337f9:	48 c7 45 a8 20 07 00 	mov    QWORD PTR [rbp-0x58],0x720
   180d33800:	00 
   180d33801:	4c 89 7d a0          	mov    QWORD PTR [rbp-0x60],r15
   180d33805:	0f 10 45 a0          	movups xmm0,XMMWORD PTR [rbp-0x60]
   180d33809:	4c 89 65 b0          	mov    QWORD PTR [rbp-0x50],r12
   180d3380d:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
   180d33812:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   180d33816:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   180d3381b:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   180d33821:	ba 65 00 00 00       	mov    edx,0x65
   180d33826:	48 8b cf             	mov    rcx,rdi
   180d33829:	e8 c2 ca 0e 00       	call   0x180e202f0
   180d3382e:	84 c0                	test   al,al
   180d33830:	74 38                	je     0x180d3386a
   180d33832:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d33835:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   180d33839:	8b 15 fd 33 a0 02    	mov    edx,DWORD PTR [rip+0x2a033fd]        # 0x183736c3c
   180d3383f:	48 8b cf             	mov    rcx,rdi
   180d33842:	48 c7 45 a8 25 07 00 	mov    QWORD PTR [rbp-0x58],0x725
   180d33849:	00 
   180d3384a:	4c 89 7d a0          	mov    QWORD PTR [rbp-0x60],r15
   180d3384e:	0f 10 45 a0          	movups xmm0,XMMWORD PTR [rbp-0x60]
   180d33852:	4c 89 65 b0          	mov    QWORD PTR [rbp-0x50],r12
   180d33856:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
   180d3385b:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   180d3385f:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   180d33864:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   180d3386a:	48 8b cf             	mov    rcx,rdi
   180d3386d:	e8 5e c5 8b ff       	call   0x1805efdd0
   180d33872:	48 8b f0             	mov    rsi,rax
   180d33875:	48 85 c0             	test   rax,rax
   180d33878:	0f 84 ff 00 00 00    	je     0x180d3397d
   180d3387e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   180d33881:	48 8b c8             	mov    rcx,rax
   180d33884:	ff 92 30 05 00 00    	call   QWORD PTR [rdx+0x530]
   180d3388a:	84 c0                	test   al,al
   180d3388c:	0f 84 a3 00 00 00    	je     0x180d33935
   180d33892:	48 8b 8f 50 0c 00 00 	mov    rcx,QWORD PTR [rdi+0xc50]
   180d33899:	48 8b 11             	mov    rdx,QWORD PTR [rcx]
   180d3389c:	4c 8b 82 e0 00 00 00 	mov    r8,QWORD PTR [rdx+0xe0]
   180d338a3:	48 8b d6             	mov    rdx,rsi
   180d338a6:	41 ff d0             	call   r8
   180d338a9:	8b 15 bd 73 e9 02    	mov    edx,DWORD PTR [rip+0x2e973bd]        # 0x183bcac6c
   180d338af:	48 8b cf             	mov    rcx,rdi
   180d338b2:	84 c0                	test   al,al
   180d338b4:	74 38                	je     0x180d338ee
   180d338b6:	48 8d 05 23 16 ef 01 	lea    rax,[rip+0x1ef1623]        # 0x182c24ee0
   180d338bd:	48 c7 45 a8 41 07 00 	mov    QWORD PTR [rbp-0x58],0x741
   180d338c4:	00 
   180d338c5:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
   180d338c9:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   180d338cd:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
   180d338d2:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d338d5:	4c 89 7d a0          	mov    QWORD PTR [rbp-0x60],r15
   180d338d9:	0f 10 45 a0          	movups xmm0,XMMWORD PTR [rbp-0x60]
   180d338dd:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   180d338e2:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   180d338e6:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   180d338ec:	eb 05                	jmp    0x180d338f3
   180d338ee:	e8 cd ea 8a ff       	call   0x1805e23c0
   180d338f3:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d338f6:	48 8b cf             	mov    rcx,rdi
   180d338f9:	ff 90 e8 0f 00 00    	call   QWORD PTR [rax+0xfe8]
   180d338ff:	84 c0                	test   al,al
   180d33901:	74 22                	je     0x180d33925
   180d33903:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d33906:	48 8b d6             	mov    rdx,rsi
   180d33909:	48 8b cf             	mov    rcx,rdi
   180d3390c:	ff 90 a8 0d 00 00    	call   QWORD PTR [rax+0xda8]
   180d33912:	84 c0                	test   al,al
   180d33914:	74 0f                	je     0x180d33925
   180d33916:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d33919:	48 8b d6             	mov    rdx,rsi
   180d3391c:	48 8b cf             	mov    rcx,rdi
   180d3391f:	ff 90 e0 10 00 00    	call   QWORD PTR [rax+0x10e0]
   180d33925:	8b 15 25 33 a0 02    	mov    edx,DWORD PTR [rip+0x2a03325]        # 0x183736c50
   180d3392b:	48 c7 45 a8 2d 07 00 	mov    QWORD PTR [rbp-0x58],0x72d
   180d33932:	00 
   180d33933:	eb 56                	jmp    0x180d3398b
   180d33935:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d33938:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   180d3393c:	8b 15 12 33 a0 02    	mov    edx,DWORD PTR [rip+0x2a03312]        # 0x183736c54
   180d33942:	48 8b cf             	mov    rcx,rdi
   180d33945:	48 c7 45 a8 31 07 00 	mov    QWORD PTR [rbp-0x58],0x731
   180d3394c:	00 
   180d3394d:	4c 89 7d a0          	mov    QWORD PTR [rbp-0x60],r15
   180d33951:	0f 10 45 a0          	movups xmm0,XMMWORD PTR [rbp-0x60]
   180d33955:	4c 89 65 b0          	mov    QWORD PTR [rbp-0x50],r12
   180d33959:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
   180d3395e:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   180d33962:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   180d33967:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   180d3396d:	8b 15 1d 73 e9 02    	mov    edx,DWORD PTR [rip+0x2e9731d]        # 0x183bcac90
   180d33973:	48 c7 45 a8 32 07 00 	mov    QWORD PTR [rbp-0x58],0x732
   180d3397a:	00 
   180d3397b:	eb 0e                	jmp    0x180d3398b
   180d3397d:	8b 15 d1 32 a0 02    	mov    edx,DWORD PTR [rip+0x2a032d1]        # 0x183736c54
   180d33983:	48 c7 45 a8 37 07 00 	mov    QWORD PTR [rbp-0x58],0x737
   180d3398a:	00 
   180d3398b:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180d3398e:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   180d33992:	4c 89 7d a0          	mov    QWORD PTR [rbp-0x60],r15
   180d33996:	48 8b cf             	mov    rcx,rdi
   180d33999:	0f 10 45 a0          	movups xmm0,XMMWORD PTR [rbp-0x60]
   180d3399d:	4c 89 65 b0          	mov    QWORD PTR [rbp-0x50],r12
   180d339a1:	f2 0f 10 4d b0       	movsd  xmm1,QWORD PTR [rbp-0x50]
   180d339a6:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   180d339aa:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   180d339af:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   180d339b5:	ff d3                	call   rbx
   180d339b7:	4c 8d 9c 24 80 00 00 	lea    r11,[rsp+0x80]
   180d339be:	00 
   180d339bf:	49 8b 5b 20          	mov    rbx,QWORD PTR [r11+0x20]
   180d339c3:	49 8b 73 28          	mov    rsi,QWORD PTR [r11+0x28]
   180d339c7:	49 8b 7b 30          	mov    rdi,QWORD PTR [r11+0x30]
   180d339cb:	4d 8b 63 38          	mov    r12,QWORD PTR [r11+0x38]
   180d339cf:	49 8b e3             	mov    rsp,r11
   180d339d2:	41 5f                	pop    r15
   180d339d4:	41 5e                	pop    r14
   180d339d6:	5d                   	pop    rbp
   180d339d7:	c3                   	ret


bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001806f35a0 <.text+0x6f25a0>:
   1806f35a0:	40 55                	rex push rbp
   1806f35a2:	53                   	push   rbx
   1806f35a3:	56                   	push   rsi
   1806f35a4:	57                   	push   rdi
   1806f35a5:	41 54                	push   r12
   1806f35a7:	41 55                	push   r13
   1806f35a9:	41 56                	push   r14
   1806f35ab:	41 57                	push   r15
   1806f35ad:	48 8d 6c 24 88       	lea    rbp,[rsp-0x78]
   1806f35b2:	48 81 ec 78 01 00 00 	sub    rsp,0x178
   1806f35b9:	33 db                	xor    ebx,ebx
   1806f35bb:	0f 29 bc 24 50 01 00 	movaps XMMWORD PTR [rsp+0x150],xmm7
   1806f35c2:	00 
   1806f35c3:	89 1d 1f 73 4d 03    	mov    DWORD PTR [rip+0x34d731f],ebx        # 0x183bca8e8
   1806f35c9:	4c 8b f9             	mov    r15,rcx
   1806f35cc:	0f 31                	rdtsc
   1806f35ce:	48 8b 3d cb ef 53 03 	mov    rdi,QWORD PTR [rip+0x353efcb]        # 0x183c325a0
   1806f35d5:	48 c1 e2 20          	shl    rdx,0x20
   1806f35d9:	48 0b c2             	or     rax,rdx
   1806f35dc:	48 89 05 fd 72 4d 03 	mov    QWORD PTR [rip+0x34d72fd],rax        # 0x183bca8e0
   1806f35e3:	48 8b 05 ce 81 c0 03 	mov    rax,QWORD PTR [rip+0x3c081ce]        # 0x1842fb7b8
   1806f35ea:	4c 8b 61 38          	mov    r12,QWORD PTR [rcx+0x38]
   1806f35ee:	8b 70 58             	mov    esi,DWORD PTR [rax+0x58]
   1806f35f1:	85 f6                	test   esi,esi
   1806f35f3:	49 8b 8c 24 00 0e 00 	mov    rcx,QWORD PTR [r12+0xe00]
   1806f35fa:	00 
   1806f35fb:	0f 95 85 d0 00 00 00 	setne  BYTE PTR [rbp+0xd0]
   1806f3602:	89 b5 d8 00 00 00    	mov    DWORD PTR [rbp+0xd8],esi
   1806f3608:	e8 83 3a f2 ff       	call   0x180617090
   1806f360d:	33 d2                	xor    edx,edx
   1806f360f:	48 8d 0d 3a f2 53 03 	lea    rcx,[rip+0x353f23a]        # 0x183c32850
   1806f3616:	41 b8 30 02 00 00    	mov    r8d,0x230
   1806f361c:	e8 7f 81 22 02       	call   0x18291b7a0
   1806f3621:	f2 0f 10 3d 4f 3d 2e 	movsd  xmm7,QWORD PTR [rip+0x22e3d4f]        # 0x1829d7378
   1806f3628:	02 
   1806f3629:	4c 8d 35 20 f2 53 03 	lea    r14,[rip+0x353f220]        # 0x183c32850
   1806f3630:	32 c0                	xor    al,al
   1806f3632:	89 1d 38 ef 53 03    	mov    DWORD PTR [rip+0x353ef38],ebx        # 0x183c32570
   1806f3638:	88 85 c0 00 00 00    	mov    BYTE PTR [rbp+0xc0],al
   1806f363e:	c6 85 c8 00 00 00 01 	mov    BYTE PTR [rbp+0xc8],0x1
   1806f3645:	4c 89 75 b0          	mov    QWORD PTR [rbp-0x50],r14
   1806f3649:	0f 29 b4 24 60 01 00 	movaps XMMWORD PTR [rsp+0x160],xmm6
   1806f3650:	00 
   1806f3651:	4c 8d 2d a8 ce 42 02 	lea    r13,[rip+0x242cea8]        # 0x182b20500
   1806f3658:	84 c0                	test   al,al
   1806f365a:	0f 85 57 08 00 00    	jne    0x1806f3eb7
   1806f3660:	49 83 7f 60 00       	cmp    QWORD PTR [r15+0x60],0x0
   1806f3665:	74 7f                	je     0x1806f36e6
   1806f3667:	41 83 7f 4c 03       	cmp    DWORD PTR [r15+0x4c],0x3
   1806f366c:	75 78                	jne    0x1806f36e6
   1806f366e:	49 8b cf             	mov    rcx,r15
   1806f3671:	e8 da 0b 00 00       	call   0x1806f4250
   1806f3676:	8b 15 1c 76 4d 03    	mov    edx,DWORD PTR [rip+0x34d761c]        # 0x183bcac98
   1806f367c:	49 8b cc             	mov    rcx,r12
   1806f367f:	e8 fc 0d f0 ff       	call   0x1805f4480
   1806f3684:	84 c0                	test   al,al
   1806f3686:	74 51                	je     0x1806f36d9
   1806f3688:	8b 15 06 76 4d 03    	mov    edx,DWORD PTR [rip+0x34d7606]        # 0x183bcac94
   1806f368e:	49 8b cc             	mov    rcx,r12
   1806f3691:	e8 2a ed ee ff       	call   0x1805e23c0
   1806f3696:	8b 15 fc 75 4d 03    	mov    edx,DWORD PTR [rip+0x34d75fc]        # 0x183bcac98
   1806f369c:	48 8d 05 ed ce 42 02 	lea    rax,[rip+0x242ceed]        # 0x182b20590
   1806f36a3:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
   1806f36a7:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   1806f36ab:	f2 0f 10 4d 80       	movsd  xmm1,QWORD PTR [rbp-0x80]
   1806f36b0:	49 8b cc             	mov    rcx,r12
   1806f36b3:	49 8b 04 24          	mov    rax,QWORD PTR [r12]
   1806f36b7:	48 c7 44 24 78 4c 03 	mov    QWORD PTR [rsp+0x78],0x34c
   1806f36be:	00 00 
   1806f36c0:	4c 89 6c 24 70       	mov    QWORD PTR [rsp+0x70],r13
   1806f36c5:	0f 10 44 24 70       	movups xmm0,XMMWORD PTR [rsp+0x70]
   1806f36ca:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   1806f36cf:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   1806f36d3:	ff 90 50 0d 00 00    	call   QWORD PTR [rax+0xd50]
   1806f36d9:	f6 05 70 76 4d 03 02 	test   BYTE PTR [rip+0x34d7670],0x2        # 0x183bcad50
   1806f36e0:	0f 85 a7 07 00 00    	jne    0x1806f3e8d
   1806f36e6:	4c 63 2d 83 ee 53 03 	movsxd r13,DWORD PTR [rip+0x353ee83]        # 0x183c32570
   1806f36ed:	41 8d 45 01          	lea    eax,[r13+0x1]
   1806f36f1:	89 05 79 ee 53 03    	mov    DWORD PTR [rip+0x353ee79],eax        # 0x183c32570
   1806f36f7:	41 8b 84 24 40 0c 00 	mov    eax,DWORD PTR [r12+0xc40]
   1806f36fe:	00 
   1806f36ff:	85 c0                	test   eax,eax
   1806f3701:	74 0e                	je     0x1806f3711
   1806f3703:	41 3b 84 24 48 0c 00 	cmp    eax,DWORD PTR [r12+0xc48]
   1806f370a:	00 
   1806f370b:	74 04                	je     0x1806f3711
   1806f370d:	b3 01                	mov    bl,0x1
   1806f370f:	eb 02                	jmp    0x1806f3713
   1806f3711:	32 db                	xor    bl,bl
   1806f3713:	49 8b 04 24          	mov    rax,QWORD PTR [r12]
   1806f3717:	48 8d 54 24 60       	lea    rdx,[rsp+0x60]
   1806f371c:	49 8b cc             	mov    rcx,r12
   1806f371f:	ff 90 58 0d 00 00    	call   QWORD PTR [rax+0xd58]
   1806f3725:	0f 57 c0             	xorps  xmm0,xmm0
   1806f3728:	0f b7 00             	movzx  eax,WORD PTR [rax]
   1806f372b:	66 89 45 48          	mov    WORD PTR [rbp+0x48],ax
   1806f372f:	49 8b 47 60          	mov    rax,QWORD PTR [r15+0x60]
   1806f3733:	0f 11 45 28          	movups XMMWORD PTR [rbp+0x28],xmm0
   1806f3737:	0f 11 45 38          	movups XMMWORD PTR [rbp+0x38],xmm0
   1806f373b:	48 85 c0             	test   rax,rax
   1806f373e:	74 10                	je     0x1806f3750
   1806f3740:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
   1806f3743:	41 39 47 48          	cmp    DWORD PTR [r15+0x48],eax
   1806f3747:	74 21                	je     0x1806f376a
   1806f3749:	41 80 7f 5b 00       	cmp    BYTE PTR [r15+0x5b],0x0
   1806f374e:	75 1a                	jne    0x1806f376a
   1806f3750:	4c 8d 45 28          	lea    r8,[rbp+0x28]
   1806f3754:	b2 01                	mov    dl,0x1
   1806f3756:	49 8b cc             	mov    rcx,r12
   1806f3759:	e8 f2 51 f0 ff       	call   0x1805f8950
   1806f375e:	84 c0                	test   al,al
   1806f3760:	74 08                	je     0x1806f376a
   1806f3762:	84 db                	test   bl,bl
   1806f3764:	0f 84 02 04 00 00    	je     0x1806f3b6c
   1806f376a:	8b 15 28 75 4d 03    	mov    edx,DWORD PTR [rip+0x34d7528]        # 0x183bcac98
   1806f3770:	49 8b cc             	mov    rcx,r12
   1806f3773:	e8 08 0d f0 ff       	call   0x1805f4480
   1806f3778:	8b 15 16 75 4d 03    	mov    edx,DWORD PTR [rip+0x34d7516]        # 0x183bcac94
   1806f377e:	49 8b cc             	mov    rcx,r12
   1806f3781:	0f b6 d8             	movzx  ebx,al
   1806f3784:	e8 f7 0c f0 ff       	call   0x1805f4480
   1806f3789:	0f b6 cb             	movzx  ecx,bl
   1806f378c:	0f b6 f0             	movzx  esi,al
   1806f378f:	80 f1 01             	xor    cl,0x1
   1806f3792:	41 88 4f 5a          	mov    BYTE PTR [r15+0x5a],cl
   1806f3796:	84 c0                	test   al,al
   1806f3798:	74 07                	je     0x1806f37a1
   1806f379a:	ba 02 00 00 00       	mov    edx,0x2
   1806f379f:	eb 0c                	jmp    0x1806f37ad
   1806f37a1:	33 d2                	xor    edx,edx
   1806f37a3:	b8 01 00 00 00       	mov    eax,0x1
   1806f37a8:	84 db                	test   bl,bl
   1806f37aa:	0f 44 d0             	cmove  edx,eax
   1806f37ad:	49 8b 04 24          	mov    rax,QWORD PTR [r12]
   1806f37b1:	4c 8b 90 10 0c 00 00 	mov    r10,QWORD PTR [rax+0xc10]
   1806f37b8:	49 8b 47 60          	mov    rax,QWORD PTR [r15+0x60]
   1806f37bc:	48 85 c0             	test   rax,rax
   1806f37bf:	75 09                	jne    0x1806f37ca
   1806f37c1:	48 8b 05 d8 ed 53 03 	mov    rax,QWORD PTR [rip+0x353edd8]        # 0x183c325a0
   1806f37c8:	eb 03                	jmp    0x1806f37cd
   1806f37ca:	48 8b 00             	mov    rax,QWORD PTR [rax]
   1806f37cd:	4c 8d 4d 28          	lea    r9,[rbp+0x28]
   1806f37d1:	48 89 45 88          	mov    QWORD PTR [rbp-0x78],rax
   1806f37d5:	4c 8d 45 88          	lea    r8,[rbp-0x78]
   1806f37d9:	49 8b cc             	mov    rcx,r12
   1806f37dc:	41 ff d2             	call   r10
   1806f37df:	40 84 f6             	test   sil,sil
   1806f37e2:	74 1f                	je     0x1806f3803
   1806f37e4:	66 41 83 7f 58 20    	cmp    WORD PTR [r15+0x58],0x20
   1806f37ea:	74 17                	je     0x1806f3803
   1806f37ec:	41 8b 84 24 48 0c 00 	mov    eax,DWORD PTR [r12+0xc48]
   1806f37f3:	00 
   1806f37f4:	41 39 84 24 40 0c 00 	cmp    DWORD PTR [r12+0xc40],eax
   1806f37fb:	00 
   1806f37fc:	75 05                	jne    0x1806f3803
   1806f37fe:	40 b6 01             	mov    sil,0x1
   1806f3801:	eb 03                	jmp    0x1806f3806
   1806f3803:	40 32 f6             	xor    sil,sil
   1806f3806:	49 8b 4f 60          	mov    rcx,QWORD PTR [r15+0x60]
   1806f380a:	48 8b 1d 8f ed 53 03 	mov    rbx,QWORD PTR [rip+0x353ed8f]        # 0x183c325a0
   1806f3811:	49 63 47 48          	movsxd rax,DWORD PTR [r15+0x48]
   1806f3815:	48 85 c9             	test   rcx,rcx
   1806f3818:	74 2f                	je     0x1806f3849
   1806f381a:	85 c0                	test   eax,eax
   1806f381c:	78 2b                	js     0x1806f3849
   1806f381e:	3b 41 10             	cmp    eax,DWORD PTR [rcx+0x10]
   1806f3821:	7d 26                	jge    0x1806f3849
   1806f3823:	48 8d 14 40          	lea    rdx,[rax+rax*2]
   1806f3827:	48 c1 e2 04          	shl    rdx,0x4
   1806f382b:	48 03 51 08          	add    rdx,QWORD PTR [rcx+0x8]
   1806f382f:	74 18                	je     0x1806f3849
   1806f3831:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   1806f3835:	41 b8 02 00 00 00    	mov    r8d,0x2
   1806f383b:	e8 f0 6a f1 ff       	call   0x18060a330
   1806f3840:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   1806f3844:	e8 d7 41 f1 ff       	call   0x180607a20
   1806f3849:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   1806f384d:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
   1806f3851:	44 0f b6 c6          	movzx  r8d,sil
   1806f3855:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806f3858:	48 89 5d b8          	mov    QWORD PTR [rbp-0x48],rbx
   1806f385c:	ff 90 b0 0c 00 00    	call   QWORD PTR [rax+0xcb0]
   1806f3862:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   1806f3866:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806f3869:	ff 90 60 0d 00 00    	call   QWORD PTR [rax+0xd60]
   1806f386f:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   1806f3873:	80 b9 31 0d 00 00 00 	cmp    BYTE PTR [rcx+0xd31],0x0
   1806f387a:	75 09                	jne    0x1806f3885
   1806f387c:	80 b9 32 0d 00 00 00 	cmp    BYTE PTR [rcx+0xd32],0x0
   1806f3883:	74 09                	je     0x1806f388e
   1806f3885:	80 b9 48 0d 00 00 00 	cmp    BYTE PTR [rcx+0xd48],0x0
   1806f388c:	74 40                	je     0x1806f38ce
   1806f388e:	0f 57 c0             	xorps  xmm0,xmm0
   1806f3891:	4c 8d 45 00          	lea    r8,[rbp+0x0]
   1806f3895:	b8 ff ff 00 00       	mov    eax,0xffff
   1806f389a:	33 d2                	xor    edx,edx
   1806f389c:	0f 11 45 00          	movups XMMWORD PTR [rbp+0x0],xmm0
   1806f38a0:	66 89 45 20          	mov    WORD PTR [rbp+0x20],ax
   1806f38a4:	0f 11 45 10          	movups XMMWORD PTR [rbp+0x10],xmm0
   1806f38a8:	e8 e3 ae ee ff       	call   0x1805de790
   1806f38ad:	48 8b 05 8c ef 53 03 	mov    rax,QWORD PTR [rip+0x353ef8c]        # 0x183c32840
   1806f38b4:	48 8d 55 00          	lea    rdx,[rbp+0x0]
   1806f38b8:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   1806f38bc:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   1806f38c0:	74 07                	je     0x1806f38c9
   1806f38c2:	e8 e9 63 f1 ff       	call   0x180609cb0
   1806f38c7:	eb 05                	jmp    0x1806f38ce
   1806f38c9:	e8 62 5f f1 ff       	call   0x180609830
   1806f38ce:	49 8b cc             	mov    rcx,r12
   1806f38d1:	e8 5a 0f f2 ff       	call   0x180614830
   1806f38d6:	84 c0                	test   al,al
   1806f38d8:	74 4e                	je     0x1806f3928
   1806f38da:	49 8b 04 24          	mov    rax,QWORD PTR [r12]
   1806f38de:	49 8b cc             	mov    rcx,r12
   1806f38e1:	ff 90 f8 0c 00 00    	call   QWORD PTR [rax+0xcf8]
   1806f38e7:	48 8d 0d 12 cc 42 02 	lea    rcx,[rip+0x242cc12]        # 0x182b20500
   1806f38ee:	48 c7 44 24 78 a5 03 	mov    QWORD PTR [rsp+0x78],0x3a5
   1806f38f5:	00 00 
   1806f38f7:	48 89 4c 24 70       	mov    QWORD PTR [rsp+0x70],rcx
   1806f38fc:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   1806f3900:	0f 10 44 24 70       	movups xmm0,XMMWORD PTR [rsp+0x70]
   1806f3905:	48 8d 0d 84 cc 42 02 	lea    rcx,[rip+0x242cc84]        # 0x182b20590
   1806f390c:	8b d0                	mov    edx,eax
   1806f390e:	48 89 4d 80          	mov    QWORD PTR [rbp-0x80],rcx
   1806f3912:	49 8b cc             	mov    rcx,r12
   1806f3915:	f2 0f 10 4d 80       	movsd  xmm1,QWORD PTR [rbp-0x80]
   1806f391a:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   1806f391f:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   1806f3923:	e8 e8 f6 f1 ff       	call   0x180613010
   1806f3928:	49 8b cc             	mov    rcx,r12
   1806f392b:	40 84 f6             	test   sil,sil
   1806f392e:	0f 84 c7 00 00 00    	je     0x1806f39fb
   1806f3934:	48 ba 00 00 00 00 01 	movabs rdx,0x100000000
   1806f393b:	00 00 00 
   1806f393e:	e8 dd c4 72 00       	call   0x180e1fe20
   1806f3943:	84 c0                	test   al,al
   1806f3945:	74 14                	je     0x1806f395b
   1806f3947:	4c 8d 05 5a cc 42 02 	lea    r8,[rip+0x242cc5a]        # 0x182b205a8
   1806f394e:	ba 01 00 00 00       	mov    edx,0x1
   1806f3953:	49 8b cc             	mov    rcx,r12
   1806f3956:	e8 15 e9 f2 ff       	call   0x180622270
   1806f395b:	49 6b dd 38          	imul   rbx,r13,0x38
   1806f395f:	33 f6                	xor    esi,esi
   1806f3961:	48 8d 0d e8 ee 53 03 	lea    rcx,[rip+0x353eee8]        # 0x183c32850
   1806f3968:	89 74 0b 10          	mov    DWORD PTR [rbx+rcx*1+0x10],esi
   1806f396c:	0f 31                	rdtsc
   1806f396e:	48 c1 e2 20          	shl    rdx,0x20
   1806f3972:	4c 8d 4c 24 40       	lea    r9,[rsp+0x40]
   1806f3977:	48 0b c2             	or     rax,rdx
   1806f397a:	48 89 75 90          	mov    QWORD PTR [rbp-0x70],rsi
   1806f397e:	48 89 44 0b 08       	mov    QWORD PTR [rbx+rcx*1+0x8],rax
   1806f3983:	4c 8d 44 24 48       	lea    r8,[rsp+0x48]
   1806f3988:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   1806f398c:	48 8d 55 90          	lea    rdx,[rbp-0x70]
   1806f3990:	66 41 c7 87 c0 00 00 	mov    WORD PTR [r15+0xc0],0x1
   1806f3997:	00 01 00 
   1806f399a:	48 89 74 24 48       	mov    QWORD PTR [rsp+0x48],rsi
   1806f399f:	48 89 74 24 40       	mov    QWORD PTR [rsp+0x40],rsi
   1806f39a4:	e8 67 cb ef ff       	call   0x1805f0510
   1806f39a9:	66 41 89 b7 c0 00 00 	mov    WORD PTR [r15+0xc0],si
   1806f39b0:	00 
   1806f39b1:	0f 31                	rdtsc
   1806f39b3:	48 c1 e2 20          	shl    rdx,0x20
   1806f39b7:	48 8d 0d 92 ee 53 03 	lea    rcx,[rip+0x353ee92]        # 0x183c32850
   1806f39be:	48 0b c2             	or     rax,rdx
   1806f39c1:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
   1806f39c5:	48 2b 44 0b 08       	sub    rax,QWORD PTR [rbx+rcx*1+0x8]
   1806f39ca:	48 89 44 0b 08       	mov    QWORD PTR [rbx+rcx*1+0x8],rax
   1806f39cf:	48 85 d2             	test   rdx,rdx
   1806f39d2:	0f 84 cf 00 00 00    	je     0x1806f3aa7
   1806f39d8:	48 8b 44 24 40       	mov    rax,QWORD PTR [rsp+0x40]
   1806f39dd:	4c 8d 4c 24 50       	lea    r9,[rsp+0x50]
   1806f39e2:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   1806f39e7:	4c 8d 44 24 58       	lea    r8,[rsp+0x58]
   1806f39ec:	48 8b 44 24 48       	mov    rax,QWORD PTR [rsp+0x48]
   1806f39f1:	48 89 44 24 58       	mov    QWORD PTR [rsp+0x58],rax
   1806f39f6:	e9 9f 00 00 00       	jmp    0x1806f3a9a
   1806f39fb:	41 8b 94 24 48 0c 00 	mov    edx,DWORD PTR [r12+0xc48]
   1806f3a02:	00 
   1806f3a03:	e8 88 36 f0 ff       	call   0x1805f7090
   1806f3a08:	49 6b dd 38          	imul   rbx,r13,0x38
   1806f3a0c:	33 c9                	xor    ecx,ecx
   1806f3a0e:	48 8d 35 3b ee 53 03 	lea    rsi,[rip+0x353ee3b]        # 0x183c32850
   1806f3a15:	89 4c 33 10          	mov    DWORD PTR [rbx+rsi*1+0x10],ecx
   1806f3a19:	0f 31                	rdtsc
   1806f3a1b:	48 c1 e2 20          	shl    rdx,0x20
   1806f3a1f:	4c 8d 4c 24 48       	lea    r9,[rsp+0x48]
   1806f3a24:	48 0b c2             	or     rax,rdx
   1806f3a27:	48 89 4d 98          	mov    QWORD PTR [rbp-0x68],rcx
   1806f3a2b:	48 89 44 33 08       	mov    QWORD PTR [rbx+rsi*1+0x8],rax
   1806f3a30:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   1806f3a35:	48 89 4c 24 40       	mov    QWORD PTR [rsp+0x40],rcx
   1806f3a3a:	48 8d 55 98          	lea    rdx,[rbp-0x68]
   1806f3a3e:	48 89 4c 24 48       	mov    QWORD PTR [rsp+0x48],rcx
   1806f3a43:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   1806f3a47:	66 41 c7 87 c0 00 00 	mov    WORD PTR [r15+0xc0],0x1
   1806f3a4e:	00 01 00 
   1806f3a51:	e8 7a f2 ef ff       	call   0x1805f2cd0
   1806f3a56:	66 41 c7 87 c0 00 00 	mov    WORD PTR [r15+0xc0],0x0
   1806f3a5d:	00 00 00 
   1806f3a60:	0f 31                	rdtsc
   1806f3a62:	48 c1 e2 20          	shl    rdx,0x20
   1806f3a66:	48 0b c2             	or     rax,rdx
   1806f3a69:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
   1806f3a6d:	48 2b 44 33 08       	sub    rax,QWORD PTR [rbx+rsi*1+0x8]
   1806f3a72:	48 89 44 33 08       	mov    QWORD PTR [rbx+rsi*1+0x8],rax
   1806f3a77:	48 85 d2             	test   rdx,rdx
   1806f3a7a:	74 2b                	je     0x1806f3aa7
   1806f3a7c:	48 8b 44 24 48       	mov    rax,QWORD PTR [rsp+0x48]
   1806f3a81:	4c 8d 4c 24 58       	lea    r9,[rsp+0x58]
   1806f3a86:	48 89 44 24 58       	mov    QWORD PTR [rsp+0x58],rax
   1806f3a8b:	4c 8d 44 24 50       	lea    r8,[rsp+0x50]
   1806f3a90:	48 8b 44 24 40       	mov    rax,QWORD PTR [rsp+0x40]
   1806f3a95:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   1806f3a9a:	49 8b cf             	mov    rcx,r15
   1806f3a9d:	c6 44 24 20 01       	mov    BYTE PTR [rsp+0x20],0x1
   1806f3aa2:	e8 19 bb ff ff       	call   0x1806ef5c0
   1806f3aa7:	49 8b 47 60          	mov    rax,QWORD PTR [r15+0x60]
   1806f3aab:	48 85 c0             	test   rax,rax
   1806f3aae:	0f 84 b2 00 00 00    	je     0x1806f3b66
   1806f3ab4:	48 3b 3d e5 ea 53 03 	cmp    rdi,QWORD PTR [rip+0x353eae5]        # 0x183c325a0
   1806f3abb:	48 8b 00             	mov    rax,QWORD PTR [rax]
   1806f3abe:	75 08                	jne    0x1806f3ac8
   1806f3ac0:	48 8b f8             	mov    rdi,rax
   1806f3ac3:	e9 9e 00 00 00       	jmp    0x1806f3b66
   1806f3ac8:	48 3b f8             	cmp    rdi,rax
   1806f3acb:	0f 85 95 00 00 00    	jne    0x1806f3b66
   1806f3ad1:	49 8b 54 24 10       	mov    rdx,QWORD PTR [r12+0x10]
   1806f3ad6:	48 8d 4c 24 64       	lea    rcx,[rsp+0x64]
   1806f3adb:	c6 85 c0 00 00 00 01 	mov    BYTE PTR [rbp+0xc0],0x1
   1806f3ae2:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1806f3ae5:	e8 36 a8 31 00       	call   0x180a0e320
   1806f3aea:	48 8d 4c 24 64       	lea    rcx,[rsp+0x64]
   1806f3aef:	e8 cc b4 b7 ff       	call   0x18026efc0
   1806f3af4:	48 8b 05 05 03 13 03 	mov    rax,QWORD PTR [rip+0x3130305]        # 0x183823e00
   1806f3afb:	48 8d 35 a4 d4 2c 02 	lea    rsi,[rip+0x22cd4a4]        # 0x1829c0fa6
   1806f3b02:	0f 57 f6             	xorps  xmm6,xmm6
   1806f3b05:	48 8d 54 24 68       	lea    rdx,[rsp+0x68]
   1806f3b0a:	f3 0f 5a f0          	cvtss2sd xmm6,xmm0
   1806f3b0e:	44 8b 70 44          	mov    r14d,DWORD PTR [rax+0x44]
   1806f3b12:	49 8b 47 60          	mov    rax,QWORD PTR [r15+0x60]
   1806f3b16:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1806f3b19:	48 85 c9             	test   rcx,rcx
   1806f3b1c:	48 0f 45 f1          	cmovne rsi,rcx
   1806f3b20:	49 8b cc             	mov    rcx,r12
   1806f3b23:	e8 58 8a de 01       	call   0x1824dc580
   1806f3b28:	49 8b 4c 24 10       	mov    rcx,QWORD PTR [r12+0x10]
   1806f3b2d:	8b 5c 24 68          	mov    ebx,DWORD PTR [rsp+0x68]
   1806f3b31:	e8 7a a1 dc 01       	call   0x1824bdcb0
   1806f3b36:	8b 0d 0c ed 53 03    	mov    ecx,DWORD PTR [rip+0x353ed0c]        # 0x183c32848
   1806f3b3c:	4c 8d 05 7d ca 42 02 	lea    r8,[rip+0x242ca7d]        # 0x182b205c0
   1806f3b43:	f2 0f 11 74 24 38    	movsd  QWORD PTR [rsp+0x38],xmm6
   1806f3b49:	4c 8b c8             	mov    r9,rax
   1806f3b4c:	44 89 74 24 30       	mov    DWORD PTR [rsp+0x30],r14d
   1806f3b51:	49 8b d4             	mov    rdx,r12
   1806f3b54:	48 89 74 24 28       	mov    QWORD PTR [rsp+0x28],rsi
   1806f3b59:	89 5c 24 20          	mov    DWORD PTR [rsp+0x20],ebx
   1806f3b5d:	e8 6e 5b f3 ff       	call   0x1806296d0
   1806f3b62:	4c 8b 75 b0          	mov    r14,QWORD PTR [rbp-0x50]
   1806f3b66:	8b b5 d8 00 00 00    	mov    esi,DWORD PTR [rbp+0xd8]
   1806f3b6c:	49 83 7f 60 00       	cmp    QWORD PTR [r15+0x60],0x0
   1806f3b71:	0f 85 e4 00 00 00    	jne    0x1806f3c5b
   1806f3b77:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   1806f3b7b:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
   1806f3b7f:	45 33 c0             	xor    r8d,r8d
   1806f3b82:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806f3b85:	4c 8b 88 b0 0c 00 00 	mov    r9,QWORD PTR [rax+0xcb0]
   1806f3b8c:	48 8b 05 0d ea 53 03 	mov    rax,QWORD PTR [rip+0x353ea0d]        # 0x183c325a0
   1806f3b93:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
   1806f3b97:	41 ff d1             	call   r9
   1806f3b9a:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   1806f3b9e:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1806f3ba1:	ff 90 60 0d 00 00    	call   QWORD PTR [rax+0xd60]
   1806f3ba7:	49 6b dd 38          	imul   rbx,r13,0x38
   1806f3bab:	33 c9                	xor    ecx,ecx
   1806f3bad:	48 8d 3d 9c ec 53 03 	lea    rdi,[rip+0x353ec9c]        # 0x183c32850
   1806f3bb4:	89 4c 3b 10          	mov    DWORD PTR [rbx+rdi*1+0x10],ecx
   1806f3bb8:	0f 31                	rdtsc
   1806f3bba:	48 c1 e2 20          	shl    rdx,0x20
   1806f3bbe:	4c 8d 4c 24 48       	lea    r9,[rsp+0x48]
   1806f3bc3:	48 0b c2             	or     rax,rdx
   1806f3bc6:	48 89 4d a0          	mov    QWORD PTR [rbp-0x60],rcx
   1806f3bca:	48 89 44 3b 08       	mov    QWORD PTR [rbx+rdi*1+0x8],rax
   1806f3bcf:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   1806f3bd4:	48 89 4c 24 40       	mov    QWORD PTR [rsp+0x40],rcx
   1806f3bd9:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
   1806f3bdd:	48 89 4c 24 48       	mov    QWORD PTR [rsp+0x48],rcx
   1806f3be2:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   1806f3be6:	66 41 c7 87 c0 00 00 	mov    WORD PTR [r15+0xc0],0x1
   1806f3bed:	00 01 00 
   1806f3bf0:	e8 db f0 ef ff       	call   0x1805f2cd0
   1806f3bf5:	66 41 c7 87 c0 00 00 	mov    WORD PTR [r15+0xc0],0x0
   1806f3bfc:	00 00 00 
   1806f3bff:	0f 31                	rdtsc
   1806f3c01:	48 c1 e2 20          	shl    rdx,0x20
   1806f3c05:	48 0b c2             	or     rax,rdx
   1806f3c08:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
   1806f3c0c:	48 2b 44 3b 08       	sub    rax,QWORD PTR [rbx+rdi*1+0x8]
   1806f3c11:	48 89 44 3b 08       	mov    QWORD PTR [rbx+rdi*1+0x8],rax
   1806f3c16:	48 85 d2             	test   rdx,rdx
   1806f3c19:	74 2b                	je     0x1806f3c46
   1806f3c1b:	48 8b 44 24 48       	mov    rax,QWORD PTR [rsp+0x48]
   1806f3c20:	4c 8d 4c 24 58       	lea    r9,[rsp+0x58]
   1806f3c25:	48 89 44 24 58       	mov    QWORD PTR [rsp+0x58],rax
   1806f3c2a:	4c 8d 44 24 50       	lea    r8,[rsp+0x50]
   1806f3c2f:	48 8b 44 24 40       	mov    rax,QWORD PTR [rsp+0x40]
   1806f3c34:	49 8b cf             	mov    rcx,r15
   1806f3c37:	48 89 44 24 50       	mov    QWORD PTR [rsp+0x50],rax
   1806f3c3c:	c6 44 24 20 01       	mov    BYTE PTR [rsp+0x20],0x1
   1806f3c41:	e8 7a b9 ff ff       	call   0x1806ef5c0
   1806f3c46:	49 8b 7f 60          	mov    rdi,QWORD PTR [r15+0x60]
   1806f3c4a:	48 85 ff             	test   rdi,rdi
   1806f3c4d:	75 09                	jne    0x1806f3c58
   1806f3c4f:	48 8b 3d 4a e9 53 03 	mov    rdi,QWORD PTR [rip+0x353e94a]        # 0x183c325a0
   1806f3c56:	eb 03                	jmp    0x1806f3c5b
   1806f3c58:	48 8b 3f             	mov    rdi,QWORD PTR [rdi]
   1806f3c5b:	49 8b 04 24          	mov    rax,QWORD PTR [r12]
   1806f3c5f:	49 8b cc             	mov    rcx,r12
   1806f3c62:	ff 90 98 0c 00 00    	call   QWORD PTR [rax+0xc98]
   1806f3c68:	49 8b 47 60          	mov    rax,QWORD PTR [r15+0x60]
   1806f3c6c:	48 85 c0             	test   rax,rax
   1806f3c6f:	0f 84 2e 02 00 00    	je     0x1806f3ea3
   1806f3c75:	83 78 10 00          	cmp    DWORD PTR [rax+0x10],0x0
   1806f3c79:	0f 84 24 02 00 00    	je     0x1806f3ea3
   1806f3c7f:	49 8b 44 24 10       	mov    rax,QWORD PTR [r12+0x10]
   1806f3c84:	8b 48 30             	mov    ecx,DWORD PTR [rax+0x30]
   1806f3c87:	c1 e9 09             	shr    ecx,0x9
   1806f3c8a:	f6 c1 01             	test   cl,0x1
   1806f3c8d:	0f 85 24 02 00 00    	jne    0x1806f3eb7
   1806f3c93:	48 8b 05 96 eb 53 03 	mov    rax,QWORD PTR [rip+0x353eb96]        # 0x183c32830
   1806f3c9a:	80 78 58 00          	cmp    BYTE PTR [rax+0x58],0x0
   1806f3c9e:	74 0d                	je     0x1806f3cad
   1806f3ca0:	48 3b 3d f9 e8 53 03 	cmp    rdi,QWORD PTR [rip+0x353e8f9]        # 0x183c325a0
   1806f3ca7:	0f 85 ea 01 00 00    	jne    0x1806f3e97
   1806f3cad:	41 83 7f 4c 00       	cmp    DWORD PTR [r15+0x4c],0x0
   1806f3cb2:	75 13                	jne    0x1806f3cc7
   1806f3cb4:	44 0f b6 85 d0 00 00 	movzx  r8d,BYTE PTR [rbp+0xd0]
   1806f3cbb:	00 
   1806f3cbc:	41 8b d5             	mov    edx,r13d
   1806f3cbf:	49 8b cf             	mov    rcx,r15
   1806f3cc2:	e8 49 a5 ff ff       	call   0x1806ee210
   1806f3cc7:	41 8b 47 4c          	mov    eax,DWORD PTR [r15+0x4c]
   1806f3ccb:	83 f8 03             	cmp    eax,0x3
   1806f3cce:	0f 84 93 01 00 00    	je     0x1806f3e67
   1806f3cd4:	85 c0                	test   eax,eax
   1806f3cd6:	0f 84 8b 01 00 00    	je     0x1806f3e67
   1806f3cdc:	8b 15 b2 6f 4d 03    	mov    edx,DWORD PTR [rip+0x34d6fb2]        # 0x183bcac94
   1806f3ce2:	49 8b cc             	mov    rcx,r12
   1806f3ce5:	e8 96 07 f0 ff       	call   0x1805f4480
   1806f3cea:	84 c0                	test   al,al
   1806f3cec:	0f 85 6b 01 00 00    	jne    0x1806f3e5d
   1806f3cf2:	49 8b 4f 60          	mov    rcx,QWORD PTR [r15+0x60]
   1806f3cf6:	49 63 47 48          	movsxd rax,DWORD PTR [r15+0x48]
   1806f3cfa:	48 85 c9             	test   rcx,rcx
   1806f3cfd:	74 17                	je     0x1806f3d16
   1806f3cff:	85 c0                	test   eax,eax
   1806f3d01:	78 13                	js     0x1806f3d16
   1806f3d03:	3b 41 10             	cmp    eax,DWORD PTR [rcx+0x10]
   1806f3d06:	7d 0e                	jge    0x1806f3d16
   1806f3d08:	48 8d 1c 40          	lea    rbx,[rax+rax*2]
   1806f3d0c:	48 c1 e3 04          	shl    rbx,0x4
   1806f3d10:	48 03 59 08          	add    rbx,QWORD PTR [rcx+0x8]
   1806f3d14:	eb 02                	jmp    0x1806f3d18
   1806f3d16:	33 db                	xor    ebx,ebx
   1806f3d18:	85 f6                	test   esi,esi
   1806f3d1a:	74 13                	je     0x1806f3d2f
   1806f3d1c:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1806f3d1f:	48 8d 0d 80 d2 2c 02 	lea    rcx,[rip+0x22cd280]        # 0x1829c0fa6
   1806f3d26:	48 85 c0             	test   rax,rax
   1806f3d29:	48 0f 45 c8          	cmovne rcx,rax
   1806f3d2d:	eb 07                	jmp    0x1806f3d36
   1806f3d2f:	48 8d 0d 82 c7 42 02 	lea    rcx,[rip+0x242c782]        # 0x182b204b8
   1806f3d36:	49 6b f5 38          	imul   rsi,r13,0x38
   1806f3d3a:	4c 8d 2d 0f eb 53 03 	lea    r13,[rip+0x353eb0f]        # 0x183c32850
   1806f3d41:	49 89 0e             	mov    QWORD PTR [r14],rcx
   1806f3d44:	42 c7 44 2e 30 00 00 	mov    DWORD PTR [rsi+r13*1+0x30],0x0
   1806f3d4b:	00 00 
   1806f3d4d:	0f 31                	rdtsc
   1806f3d4f:	48 c1 e2 20          	shl    rdx,0x20
   1806f3d53:	48 0b c2             	or     rax,rdx
   1806f3d56:	80 bd c8 00 00 00 00 	cmp    BYTE PTR [rbp+0xc8],0x0
   1806f3d5d:	4a 89 44 2e 28       	mov    QWORD PTR [rsi+r13*1+0x28],rax
   1806f3d62:	74 0f                	je     0x1806f3d73
   1806f3d64:	49 8b cc             	mov    rcx,r12
   1806f3d67:	e8 a4 eb ee ff       	call   0x1805e2910
   1806f3d6c:	c6 85 c8 00 00 00 00 	mov    BYTE PTR [rbp+0xc8],0x0
   1806f3d73:	49 8b d4             	mov    rdx,r12
   1806f3d76:	48 8d 4d c8          	lea    rcx,[rbp-0x38]
   1806f3d7a:	e8 41 49 71 00       	call   0x180e086c0
   1806f3d7f:	48 8b 0d 7a 9f bf 03 	mov    rcx,QWORD PTR [rip+0x3bf9f7a]        # 0x1842edd00
   1806f3d86:	b2 01                	mov    dl,0x1
   1806f3d88:	e8 33 3e de 01       	call   0x1824d7bc0
   1806f3d8d:	41 b8 01 00 00 00    	mov    r8d,0x1
   1806f3d93:	48 8b d3             	mov    rdx,rbx
   1806f3d96:	49 8b cc             	mov    rcx,r12
   1806f3d99:	e8 92 65 f1 ff       	call   0x18060a330
   1806f3d9e:	48 8b 0d 5b 9f bf 03 	mov    rcx,QWORD PTR [rip+0x3bf9f5b]        # 0x1842edd00
   1806f3da5:	33 d2                	xor    edx,edx
   1806f3da7:	e8 14 3e de 01       	call   0x1824d7bc0
   1806f3dac:	48 8d 4d c8          	lea    rcx,[rbp-0x38]
   1806f3db0:	e8 5b 53 71 00       	call   0x180e09110
   1806f3db5:	0f 31                	rdtsc
   1806f3db7:	48 c1 e2 20          	shl    rdx,0x20
   1806f3dbb:	48 0b c2             	or     rax,rdx
   1806f3dbe:	4a 2b 44 2e 28       	sub    rax,QWORD PTR [rsi+r13*1+0x28]
   1806f3dc3:	4a 89 44 2e 28       	mov    QWORD PTR [rsi+r13*1+0x28],rax
   1806f3dc8:	ff 15 e2 f5 2a 02    	call   QWORD PTR [rip+0x22af5e2]        # 0x1829a33b0
   1806f3dce:	48 8b c8             	mov    rcx,rax
   1806f3dd1:	0f 57 c0             	xorps  xmm0,xmm0
   1806f3dd4:	48 85 c0             	test   rax,rax
   1806f3dd7:	78 07                	js     0x1806f3de0
   1806f3dd9:	f2 48 0f 2a c0       	cvtsi2sd xmm0,rax
   1806f3dde:	eb 12                	jmp    0x1806f3df2
   1806f3de0:	48 d1 e8             	shr    rax,1
   1806f3de3:	83 e1 01             	and    ecx,0x1
   1806f3de6:	48 0b c1             	or     rax,rcx
   1806f3de9:	f2 48 0f 2a c0       	cvtsi2sd xmm0,rax
   1806f3dee:	f2 0f 58 c0          	addsd  xmm0,xmm0
   1806f3df2:	4a 8b 4c 2e 28       	mov    rcx,QWORD PTR [rsi+r13*1+0x28]
   1806f3df7:	0f 28 cf             	movaps xmm1,xmm7
   1806f3dfa:	0f 57 db             	xorps  xmm3,xmm3
   1806f3dfd:	f2 0f 5e c8          	divsd  xmm1,xmm0
   1806f3e01:	48 85 c9             	test   rcx,rcx
   1806f3e04:	78 07                	js     0x1806f3e0d
   1806f3e06:	f2 48 0f 2a d9       	cvtsi2sd xmm3,rcx
   1806f3e0b:	eb 15                	jmp    0x1806f3e22
   1806f3e0d:	48 8b c1             	mov    rax,rcx
   1806f3e10:	83 e1 01             	and    ecx,0x1
   1806f3e13:	48 d1 e8             	shr    rax,1
   1806f3e16:	48 0b c1             	or     rax,rcx
   1806f3e19:	f2 48 0f 2a d8       	cvtsi2sd xmm3,rax
   1806f3e1e:	f2 0f 58 db          	addsd  xmm3,xmm3
   1806f3e22:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1806f3e25:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
   1806f3e29:	49 8b 47 60          	mov    rax,QWORD PTR [r15+0x60]
   1806f3e2d:	f2 0f 59 d9          	mulsd  xmm3,xmm1
   1806f3e31:	48 85 c0             	test   rax,rax
   1806f3e34:	75 09                	jne    0x1806f3e3f
   1806f3e36:	48 8b 05 63 e7 53 03 	mov    rax,QWORD PTR [rip+0x353e763]        # 0x183c325a0
   1806f3e3d:	eb 03                	jmp    0x1806f3e42
   1806f3e3f:	48 8b 00             	mov    rax,QWORD PTR [rax]
   1806f3e42:	4c 8d 45 d0          	lea    r8,[rbp-0x30]
   1806f3e46:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
   1806f3e4a:	48 8d 55 a8          	lea    rdx,[rbp-0x58]
   1806f3e4e:	49 8b cc             	mov    rcx,r12
   1806f3e51:	e8 ca fd f1 ff       	call   0x180613c20
   1806f3e56:	41 83 7f 4c 03       	cmp    DWORD PTR [r15+0x4c],0x3
   1806f3e5b:	74 0a                	je     0x1806f3e67
   1806f3e5d:	b0 01                	mov    al,0x1
   1806f3e5f:	88 85 c0 00 00 00    	mov    BYTE PTR [rbp+0xc0],al
   1806f3e65:	eb 07                	jmp    0x1806f3e6e
   1806f3e67:	0f b6 85 c0 00 00 00 	movzx  eax,BYTE PTR [rbp+0xc0]
   1806f3e6e:	49 83 c6 38          	add    r14,0x38
   1806f3e72:	48 8d 0d 07 ec 53 03 	lea    rcx,[rip+0x353ec07]        # 0x183c32a80
   1806f3e79:	4c 89 75 b0          	mov    QWORD PTR [rbp-0x50],r14
   1806f3e7d:	4c 3b f1             	cmp    r14,rcx
   1806f3e80:	7d 35                	jge    0x1806f3eb7
   1806f3e82:	8b b5 d8 00 00 00    	mov    esi,DWORD PTR [rbp+0xd8]
   1806f3e88:	e9 c4 f7 ff ff       	jmp    0x1806f3651
   1806f3e8d:	41 ff 84 24 20 11 00 	inc    DWORD PTR [r12+0x1120]
   1806f3e94:	00 
   1806f3e95:	eb 20                	jmp    0x1806f3eb7
   1806f3e97:	33 d2                	xor    edx,edx
   1806f3e99:	49 8b cc             	mov    rcx,r12
   1806f3e9c:	e8 ef 9a ef ff       	call   0x1805ed990
   1806f3ea1:	eb 14                	jmp    0x1806f3eb7
   1806f3ea3:	4c 8d 05 6e c7 42 02 	lea    r8,[rip+0x242c76e]        # 0x182b20618
   1806f3eaa:	ba 01 00 00 00       	mov    edx,0x1
   1806f3eaf:	49 8b cc             	mov    rcx,r12
   1806f3eb2:	e8 b9 e3 f2 ff       	call   0x180622270
   1806f3eb7:	0f 31                	rdtsc
   1806f3eb9:	0f 28 b4 24 60 01 00 	movaps xmm6,XMMWORD PTR [rsp+0x160]
   1806f3ec0:	00 
   1806f3ec1:	0f 28 bc 24 50 01 00 	movaps xmm7,XMMWORD PTR [rsp+0x150]
   1806f3ec8:	00 
   1806f3ec9:	48 c1 e2 20          	shl    rdx,0x20
   1806f3ecd:	48 0b c2             	or     rax,rdx
   1806f3ed0:	48 2b 05 09 6a 4d 03 	sub    rax,QWORD PTR [rip+0x34d6a09]        # 0x183bca8e0
   1806f3ed7:	48 89 05 02 6a 4d 03 	mov    QWORD PTR [rip+0x34d6a02],rax        # 0x183bca8e0
   1806f3ede:	48 81 c4 78 01 00 00 	add    rsp,0x178
   1806f3ee5:	41 5f                	pop    r15
   1806f3ee7:	41 5e                	pop    r14
   1806f3ee9:	41 5d                	pop    r13
   1806f3eeb:	41 5c                	pop    r12
   1806f3eed:	5f                   	pop    rdi
   1806f3eee:	5e                   	pop    rsi
   1806f3eef:	5b                   	pop    rbx
   1806f3ef0:	5d                   	pop    rbp
   1806f3ef1:	c3                   	ret

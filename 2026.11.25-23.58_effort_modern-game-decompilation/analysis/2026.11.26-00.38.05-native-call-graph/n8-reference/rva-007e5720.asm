
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001807e5720 <.text+0x7e4720>:
   1807e5720:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
   1807e5725:	48 89 6c 24 10       	mov    QWORD PTR [rsp+0x10],rbp
   1807e572a:	48 89 74 24 18       	mov    QWORD PTR [rsp+0x18],rsi
   1807e572f:	57                   	push   rdi
   1807e5730:	41 54                	push   r12
   1807e5732:	41 55                	push   r13
   1807e5734:	41 56                	push   r14
   1807e5736:	41 57                	push   r15
   1807e5738:	48 83 ec 20          	sub    rsp,0x20
   1807e573c:	45 33 ed             	xor    r13d,r13d
   1807e573f:	48 8d 99 c0 17 00 00 	lea    rbx,[rcx+0x17c0]
   1807e5746:	4c 89 a9 24 17 00 00 	mov    QWORD PTR [rcx+0x1724],r13
   1807e574d:	44 89 a9 2c 17 00 00 	mov    DWORD PTR [rcx+0x172c],r13d
   1807e5754:	4c 89 a9 30 17 00 00 	mov    QWORD PTR [rcx+0x1730],r13
   1807e575b:	4c 89 a9 38 17 00 00 	mov    QWORD PTR [rcx+0x1738],r13
   1807e5762:	48 8b cb             	mov    rcx,rbx
   1807e5765:	e8 c6 dd 52 01       	call   0x181d13530
   1807e576a:	48 85 db             	test   rbx,rbx
   1807e576d:	48 8d 6b 20          	lea    rbp,[rbx+0x20]
   1807e5771:	b8 10 00 00 00       	mov    eax,0x10
   1807e5776:	4c 8d 73 48          	lea    r14,[rbx+0x48]
   1807e577a:	48 0f 44 e8          	cmove  rbp,rax
   1807e577e:	48 8d 7b 18          	lea    rdi,[rbx+0x18]
   1807e5782:	41 bf 38 00 00 00    	mov    r15d,0x38
   1807e5788:	41 bc 08 00 00 00    	mov    r12d,0x8
   1807e578e:	83 4d 00 01          	or     DWORD PTR [rbp+0x0],0x1
   1807e5792:	48 85 db             	test   rbx,rbx
   1807e5795:	4d 0f 44 f7          	cmove  r14,r15
   1807e5799:	49 8b 36             	mov    rsi,QWORD PTR [r14]
   1807e579c:	48 85 f6             	test   rsi,rsi
   1807e579f:	75 24                	jne    0x1807e57c5
   1807e57a1:	48 85 db             	test   rbx,rbx
   1807e57a4:	48 8b c7             	mov    rax,rdi
   1807e57a7:	49 0f 44 c4          	cmove  rax,r12
   1807e57ab:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807e57ae:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e57b2:	f6 00 01             	test   BYTE PTR [rax],0x1
   1807e57b5:	74 03                	je     0x1807e57ba
   1807e57b7:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e57ba:	e8 01 4e 97 00       	call   0x18115a5c0
   1807e57bf:	48 8b f0             	mov    rsi,rax
   1807e57c2:	49 89 06             	mov    QWORD PTR [r14],rax
   1807e57c5:	48 8b 0d 3c e6 03 03 	mov    rcx,QWORD PTR [rip+0x303e63c]        # 0x183823e08
   1807e57cc:	33 d2                	xor    edx,edx
   1807e57ce:	41 b8 ff ff ff 7f    	mov    r8d,0x7fffffff
   1807e57d4:	e8 1e d6 0a 02       	call   0x182892df7
   1807e57d9:	81 4e 10 00 08 00 00 	or     DWORD PTR [rsi+0x10],0x800
   1807e57e0:	89 46 6c             	mov    DWORD PTR [rsi+0x6c],eax
   1807e57e3:	83 4d 00 01          	or     DWORD PTR [rbp+0x0],0x1
   1807e57e7:	49 8b 06             	mov    rax,QWORD PTR [r14]
   1807e57ea:	48 85 c0             	test   rax,rax
   1807e57ed:	75 2c                	jne    0x1807e581b
   1807e57ef:	48 85 db             	test   rbx,rbx
   1807e57f2:	48 8b c7             	mov    rax,rdi
   1807e57f5:	49 0f 44 c4          	cmove  rax,r12
   1807e57f9:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807e57fc:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e5800:	f6 00 01             	test   BYTE PTR [rax],0x1
   1807e5803:	74 03                	je     0x1807e5808
   1807e5805:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e5808:	e8 b3 4d 97 00       	call   0x18115a5c0
   1807e580d:	48 85 db             	test   rbx,rbx
   1807e5810:	48 8d 4b 48          	lea    rcx,[rbx+0x48]
   1807e5814:	49 0f 44 cf          	cmove  rcx,r15
   1807e5818:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807e581b:	44 89 68 58          	mov    DWORD PTR [rax+0x58],r13d
   1807e581f:	be 10 00 00 00       	mov    esi,0x10
   1807e5824:	83 60 10 bf          	and    DWORD PTR [rax+0x10],0xffffffbf
   1807e5828:	48 8d 43 20          	lea    rax,[rbx+0x20]
   1807e582c:	48 85 db             	test   rbx,rbx
   1807e582f:	48 0f 44 c6          	cmove  rax,rsi
   1807e5833:	83 08 01             	or     DWORD PTR [rax],0x1
   1807e5836:	48 8d 43 48          	lea    rax,[rbx+0x48]
   1807e583a:	48 85 db             	test   rbx,rbx
   1807e583d:	49 0f 44 c7          	cmove  rax,r15
   1807e5841:	48 8b 00             	mov    rax,QWORD PTR [rax]
   1807e5844:	48 85 c0             	test   rax,rax
   1807e5847:	75 29                	jne    0x1807e5872
   1807e5849:	48 85 db             	test   rbx,rbx
   1807e584c:	49 0f 44 fc          	cmove  rdi,r12
   1807e5850:	48 8b 0f             	mov    rcx,QWORD PTR [rdi]
   1807e5853:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e5857:	f6 07 01             	test   BYTE PTR [rdi],0x1
   1807e585a:	74 03                	je     0x1807e585f
   1807e585c:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e585f:	e8 5c 4d 97 00       	call   0x18115a5c0
   1807e5864:	48 85 db             	test   rbx,rbx
   1807e5867:	48 8d 4b 48          	lea    rcx,[rbx+0x48]
   1807e586b:	49 0f 44 cf          	cmove  rcx,r15
   1807e586f:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807e5872:	44 89 68 5c          	mov    DWORD PTR [rax+0x5c],r13d
   1807e5876:	81 60 10 7f ff ff ff 	and    DWORD PTR [rax+0x10],0xffffff7f
   1807e587d:	48 8d 43 20          	lea    rax,[rbx+0x20]
   1807e5881:	48 85 db             	test   rbx,rbx
   1807e5884:	48 0f 44 c6          	cmove  rax,rsi
   1807e5888:	83 08 01             	or     DWORD PTR [rax],0x1
   1807e588b:	48 8d 43 48          	lea    rax,[rbx+0x48]
   1807e588f:	48 85 db             	test   rbx,rbx
   1807e5892:	49 0f 44 c7          	cmove  rax,r15
   1807e5896:	48 8b 00             	mov    rax,QWORD PTR [rax]
   1807e5899:	48 85 c0             	test   rax,rax
   1807e589c:	75 2d                	jne    0x1807e58cb
   1807e589e:	48 85 db             	test   rbx,rbx
   1807e58a1:	48 8d 43 18          	lea    rax,[rbx+0x18]
   1807e58a5:	49 0f 44 c4          	cmove  rax,r12
   1807e58a9:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807e58ac:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e58b0:	f6 00 01             	test   BYTE PTR [rax],0x1
   1807e58b3:	74 03                	je     0x1807e58b8
   1807e58b5:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e58b8:	e8 03 4d 97 00       	call   0x18115a5c0
   1807e58bd:	48 85 db             	test   rbx,rbx
   1807e58c0:	48 8d 4b 48          	lea    rcx,[rbx+0x48]
   1807e58c4:	49 0f 44 cf          	cmove  rcx,r15
   1807e58c8:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807e58cb:	44 89 68 60          	mov    DWORD PTR [rax+0x60],r13d
   1807e58cf:	81 60 10 ff fe ff ff 	and    DWORD PTR [rax+0x10],0xfffffeff
   1807e58d6:	48 8d 43 20          	lea    rax,[rbx+0x20]
   1807e58da:	48 85 db             	test   rbx,rbx
   1807e58dd:	48 0f 44 c6          	cmove  rax,rsi
   1807e58e1:	83 08 01             	or     DWORD PTR [rax],0x1
   1807e58e4:	48 8d 43 48          	lea    rax,[rbx+0x48]
   1807e58e8:	48 85 db             	test   rbx,rbx
   1807e58eb:	49 0f 44 c7          	cmove  rax,r15
   1807e58ef:	48 8b 00             	mov    rax,QWORD PTR [rax]
   1807e58f2:	48 85 c0             	test   rax,rax
   1807e58f5:	75 2d                	jne    0x1807e5924
   1807e58f7:	48 85 db             	test   rbx,rbx
   1807e58fa:	48 8d 43 18          	lea    rax,[rbx+0x18]
   1807e58fe:	49 0f 44 c4          	cmove  rax,r12
   1807e5902:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   1807e5905:	48 83 e1 fc          	and    rcx,0xfffffffffffffffc
   1807e5909:	f6 00 01             	test   BYTE PTR [rax],0x1
   1807e590c:	74 03                	je     0x1807e5911
   1807e590e:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
   1807e5911:	e8 aa 4c 97 00       	call   0x18115a5c0
   1807e5916:	48 85 db             	test   rbx,rbx
   1807e5919:	48 8d 4b 48          	lea    rcx,[rbx+0x48]
   1807e591d:	49 0f 44 cf          	cmove  rcx,r15
   1807e5921:	48 89 01             	mov    QWORD PTR [rcx],rax
   1807e5924:	81 48 10 00 02 00 00 	or     DWORD PTR [rax+0x10],0x200
   1807e592b:	48 8b 5c 24 50       	mov    rbx,QWORD PTR [rsp+0x50]
   1807e5930:	48 8b 6c 24 58       	mov    rbp,QWORD PTR [rsp+0x58]
   1807e5935:	48 8b 74 24 60       	mov    rsi,QWORD PTR [rsp+0x60]
   1807e593a:	44 89 68 64          	mov    DWORD PTR [rax+0x64],r13d
   1807e593e:	48 83 c4 20          	add    rsp,0x20
   1807e5942:	41 5f                	pop    r15
   1807e5944:	41 5e                	pop    r14
   1807e5946:	41 5d                	pop    r13
   1807e5948:	41 5c                	pop    r12
   1807e594a:	5f                   	pop    rdi
   1807e594b:	c3                   	ret

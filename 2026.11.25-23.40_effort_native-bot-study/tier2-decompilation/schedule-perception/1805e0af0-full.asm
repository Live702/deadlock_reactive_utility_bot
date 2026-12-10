
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

00000001805e0af0 <.text+0x5dfaf0>:
   1805e0af0:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   1805e0af5:	55                   	push   rbp
   1805e0af6:	56                   	push   rsi
   1805e0af7:	57                   	push   rdi
   1805e0af8:	48 81 ec 80 00 00 00 	sub    rsp,0x80
   1805e0aff:	48 8d 05 ca 37 52 02 	lea    rax,[rip+0x25237ca]        # 0x182b042d0
   1805e0b06:	48 c7 44 24 38 d2 0a 	mov    QWORD PTR [rsp+0x38],0xad2
   1805e0b0d:	00 00 
   1805e0b0f:	48 89 44 24 30       	mov    QWORD PTR [rsp+0x30],rax
   1805e0b14:	4c 8d 44 24 50       	lea    r8,[rsp+0x50]
   1805e0b19:	0f 10 44 24 30       	movups xmm0,XMMWORD PTR [rsp+0x30]
   1805e0b1e:	48 8d 05 2b 39 52 02 	lea    rax,[rip+0x252392b]        # 0x182b04450
   1805e0b25:	48 8b f1             	mov    rsi,rcx
   1805e0b28:	48 8d 15 b1 e2 10 03 	lea    rdx,[rip+0x310e2b1]        # 0x1836eede0
   1805e0b2f:	0f 29 74 24 70       	movaps XMMWORD PTR [rsp+0x70],xmm6
   1805e0b34:	48 89 44 24 40       	mov    QWORD PTR [rsp+0x40],rax
   1805e0b39:	48 8d 0d 28 39 52 02 	lea    rcx,[rip+0x2523928]        # 0x182b04468
   1805e0b40:	f2 0f 10 4c 24 40    	movsd  xmm1,QWORD PTR [rsp+0x40]
   1805e0b46:	33 ed                	xor    ebp,ebp
   1805e0b48:	f2 0f 11 4c 24 60    	movsd  QWORD PTR [rsp+0x60],xmm1
   1805e0b4e:	0f 29 44 24 50       	movaps XMMWORD PTR [rsp+0x50],xmm0
   1805e0b53:	ff 15 b7 26 3c 02    	call   QWORD PTR [rip+0x23c26b7]        # 0x1829a3210
   1805e0b59:	48 8b d6             	mov    rdx,rsi
   1805e0b5c:	48 8d 8c 24 a0 00 00 	lea    rcx,[rsp+0xa0]
   1805e0b63:	00 
   1805e0b64:	48 8b f8             	mov    rdi,rax
   1805e0b67:	e8 54 7b 82 00       	call   0x180e086c0
   1805e0b6c:	48 8b ce             	mov    rcx,rsi
   1805e0b6f:	e8 ac 0a 00 00       	call   0x1805e1620
   1805e0b74:	48 8b 8e f8 0e 00 00 	mov    rcx,QWORD PTR [rsi+0xef8]
   1805e0b7b:	e8 20 8f 06 00       	call   0x180649aa0
   1805e0b80:	48 8b 8e 20 03 00 00 	mov    rcx,QWORD PTR [rsi+0x320]
   1805e0b87:	40 38 a9 f1 02 00 00 	cmp    BYTE PTR [rcx+0x2f1],bpl
   1805e0b8e:	74 2b                	je     0x1805e0bbb
   1805e0b90:	48 85 c0             	test   rax,rax
   1805e0b93:	74 26                	je     0x1805e0bbb
   1805e0b95:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1805e0b98:	48 8b c8             	mov    rcx,rax
   1805e0b9b:	48 8b 9e f8 0d 00 00 	mov    rbx,QWORD PTR [rsi+0xdf8]
   1805e0ba2:	ff 52 10             	call   QWORD PTR [rdx+0x10]
   1805e0ba5:	ba 06 00 00 00       	mov    edx,0x6
   1805e0baa:	48 8b cb             	mov    rcx,rbx
   1805e0bad:	84 c0                	test   al,al
   1805e0baf:	41 0f 95 c0          	setne  r8b
   1805e0bb3:	41 fe c0             	inc    r8b
   1805e0bb6:	e8 45 ad 04 00       	call   0x18062b900
   1805e0bbb:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1805e0bbe:	48 8b ce             	mov    rcx,rsi
   1805e0bc1:	40 88 2d 18 e3 5e 03 	mov    BYTE PTR [rip+0x35ee318],bpl        # 0x183bceee0
   1805e0bc8:	ff 90 a0 0b 00 00    	call   QWORD PTR [rax+0xba0]
   1805e0bce:	48 8b ce             	mov    rcx,rsi
   1805e0bd1:	e8 8a 51 02 00       	call   0x180605d60
   1805e0bd6:	48 8d 8e 08 0e 00 00 	lea    rcx,[rsi+0xe08]
   1805e0bdd:	e8 1e 33 11 00       	call   0x1806f3f00
   1805e0be2:	48 8b 1e             	mov    rbx,QWORD PTR [rsi]
   1805e0be5:	48 8b ce             	mov    rcx,rsi
   1805e0be8:	ff 93 d0 08 00 00    	call   QWORD PTR [rbx+0x8d0]
   1805e0bee:	0f 28 c8             	movaps xmm1,xmm0
   1805e0bf1:	48 8b ce             	mov    rcx,rsi
   1805e0bf4:	ff 93 48 0f 00 00    	call   QWORD PTR [rbx+0xf48]
   1805e0bfa:	48 8b ce             	mov    rcx,rsi
   1805e0bfd:	e8 2e 77 5c 01       	call   0x181ba8330
   1805e0c02:	48 8b c8             	mov    rcx,rax
   1805e0c05:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1805e0c08:	ff 92 d0 00 00 00    	call   QWORD PTR [rdx+0xd0]
   1805e0c0e:	48 8d 9e d0 0e 00 00 	lea    rbx,[rsi+0xed0]
   1805e0c15:	3c 02                	cmp    al,0x2
   1805e0c17:	75 30                	jne    0x1805e0c49
   1805e0c19:	48 8b 03             	mov    rax,QWORD PTR [rbx]
   1805e0c1c:	48 85 c0             	test   rax,rax
   1805e0c1f:	48 8d 48 48          	lea    rcx,[rax+0x48]
   1805e0c23:	48 0f 44 cd          	cmove  rcx,rbp
   1805e0c27:	33 d2                	xor    edx,edx
   1805e0c29:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   1805e0c2c:	ff 50 20             	call   QWORD PTR [rax+0x20]
   1805e0c2f:	48 8b c8             	mov    rcx,rax
   1805e0c32:	48 8b 10             	mov    rdx,QWORD PTR [rax]
   1805e0c35:	ff 52 48             	call   QWORD PTR [rdx+0x48]
   1805e0c38:	83 f8 01             	cmp    eax,0x1
   1805e0c3b:	75 0c                	jne    0x1805e0c49
   1805e0c3d:	48 8b 06             	mov    rax,QWORD PTR [rsi]
   1805e0c40:	48 8b ce             	mov    rcx,rsi
   1805e0c43:	ff 90 28 0e 00 00    	call   QWORD PTR [rax+0xe28]
   1805e0c49:	48 8b 0b             	mov    rcx,QWORD PTR [rbx]
   1805e0c4c:	48 85 c9             	test   rcx,rcx
   1805e0c4f:	74 05                	je     0x1805e0c56
   1805e0c51:	e8 ba 4a 0b 00       	call   0x180695710
   1805e0c56:	48 8d 8c 24 a0 00 00 	lea    rcx,[rsp+0xa0]
   1805e0c5d:	00 
   1805e0c5e:	e8 ad 84 82 00       	call   0x180e09110
   1805e0c63:	48 8b 56 10          	mov    rdx,QWORD PTR [rsi+0x10]
   1805e0c67:	48 8d 8c 24 a0 00 00 	lea    rcx,[rsp+0xa0]
   1805e0c6e:	00 
   1805e0c6f:	48 8b 05 8a 31 24 03 	mov    rax,QWORD PTR [rip+0x324318a]        # 0x183823e00
   1805e0c76:	8b 1d 8c df 10 03    	mov    ebx,DWORD PTR [rip+0x310df8c]        # 0x1836eec08
   1805e0c7c:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   1805e0c7f:	f3 0f 10 70 54       	movss  xmm6,DWORD PTR [rax+0x54]
   1805e0c84:	e8 97 d6 42 00       	call   0x180a0e320
   1805e0c89:	0f 28 d6             	movaps xmm2,xmm6
   1805e0c8c:	48 8d 94 24 a0 00 00 	lea    rdx,[rsp+0xa0]
   1805e0c93:	00 
   1805e0c94:	48 8d 8c 24 a8 00 00 	lea    rcx,[rsp+0xa8]
   1805e0c9b:	00 
   1805e0c9c:	e8 df 13 c7 ff       	call   0x180252080
   1805e0ca1:	44 8b cb             	mov    r9d,ebx
   1805e0ca4:	48 89 6c 24 20       	mov    QWORD PTR [rsp+0x20],rbp
   1805e0ca9:	48 8d 15 40 fe ff ff 	lea    rdx,[rip+0xfffffffffffffe40]        # 0x1805e0af0
   1805e0cb0:	48 8b ce             	mov    rcx,rsi
   1805e0cb3:	44 8b 00             	mov    r8d,DWORD PTR [rax]
   1805e0cb6:	e8 95 39 85 00       	call   0x180e34650
   1805e0cbb:	ff d7                	call   rdi
   1805e0cbd:	48 8b 9c 24 b0 00 00 	mov    rbx,QWORD PTR [rsp+0xb0]
   1805e0cc4:	00 
   1805e0cc5:	0f 28 74 24 70       	movaps xmm6,XMMWORD PTR [rsp+0x70]
   1805e0cca:	48 81 c4 80 00 00 00 	add    rsp,0x80
   1805e0cd1:	5f                   	pop    rdi
   1805e0cd2:	5e                   	pop    rsi
   1805e0cd3:	5d                   	pop    rbp
   1805e0cd4:	c3                   	ret

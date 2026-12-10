
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d42b40 <.text+0xd41b40>:
   180d42b40:	48 89 5c 24 20       	mov    QWORD PTR [rsp+0x20],rbx
   180d42b45:	55                   	push   rbp
   180d42b46:	41 56                	push   r14
   180d42b48:	41 57                	push   r15
   180d42b4a:	48 8b ec             	mov    rbp,rsp
   180d42b4d:	48 83 ec 60          	sub    rsp,0x60
   180d42b51:	48 8d 05 98 16 ee 01 	lea    rax,[rip+0x1ee1698]        # 0x182c241f0
   180d42b58:	48 c7 45 c8 1e 00 00 	mov    QWORD PTR [rbp-0x38],0x1e
   180d42b5f:	00 
   180d42b60:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
   180d42b64:	4c 8d 45 e0          	lea    r8,[rbp-0x20]
   180d42b68:	0f 10 45 c0          	movups xmm0,XMMWORD PTR [rbp-0x40]
   180d42b6c:	48 8d 05 65 16 ee 01 	lea    rax,[rip+0x1ee1665]        # 0x182c241d8
   180d42b73:	4c 8b f1             	mov    r14,rcx
   180d42b76:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
   180d42b7a:	48 8d 15 ef 40 9f 02 	lea    rdx,[rip+0x29f40ef]        # 0x183736c70
   180d42b81:	f2 0f 10 4d d0       	movsd  xmm1,QWORD PTR [rbp-0x30]
   180d42b86:	48 8d 0d bb 16 ee 01 	lea    rcx,[rip+0x1ee16bb]        # 0x182c24248
   180d42b8d:	f2 0f 11 4d f0       	movsd  QWORD PTR [rbp-0x10],xmm1
   180d42b92:	45 33 ff             	xor    r15d,r15d
   180d42b95:	0f 29 45 e0          	movaps XMMWORD PTR [rbp-0x20],xmm0
   180d42b99:	ff 15 71 06 c6 01    	call   QWORD PTR [rip+0x1c60671]        # 0x1829a3210
   180d42b9f:	48 8b d8             	mov    rbx,rax
   180d42ba2:	49 8b ce             	mov    rcx,r14
   180d42ba5:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180d42ba8:	ff 90 c0 00 00 00    	call   QWORD PTR [rax+0xc0]
   180d42bae:	84 c0                	test   al,al
   180d42bb0:	0f 85 1d 01 00 00    	jne    0x180d42cd3

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d42bb6 <.text+0xd41bb6>:
   180d42bb6:	48 89 b4 24 88 00 00 	mov    QWORD PTR [rsp+0x88],rsi
   180d42bbd:	00 
   180d42bbe:	49 8b ce             	mov    rcx,r14
   180d42bc1:	48 89 bc 24 90 00 00 	mov    QWORD PTR [rsp+0x90],rdi
   180d42bc8:	00 
   180d42bc9:	e8 e2 a4 ff ff       	call   0x180d3d0b0
   180d42bce:	49 8b ce             	mov    rcx,r14
   180d42bd1:	e8 ea ac 9a ff       	call   0x1806ed8c0
   180d42bd6:	48 8b f0             	mov    rsi,rax
   180d42bd9:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d42bdc:	48 8b b9 20 0d 00 00 	mov    rdi,QWORD PTR [rcx+0xd20]
   180d42be3:	49 8b 4e 38          	mov    rcx,QWORD PTR [r14+0x38]
   180d42be7:	48 8b 51 10          	mov    rdx,QWORD PTR [rcx+0x10]
   180d42beb:	48 8d 4d 20          	lea    rcx,[rbp+0x20]
   180d42bef:	8b 52 38             	mov    edx,DWORD PTR [rdx+0x38]
   180d42bf2:	e8 29 b7 cc ff       	call   0x180a0e320
   180d42bf7:	8b 55 20             	mov    edx,DWORD PTR [rbp+0x20]
   180d42bfa:	41 b0 01             	mov    r8b,0x1
   180d42bfd:	48 8b ce             	mov    rcx,rsi
   180d42c00:	ff d7                	call   rdi
   180d42c02:	49 8b 4e 38          	mov    rcx,QWORD PTR [r14+0x38]
   180d42c06:	e8 85 9f 0d 00       	call   0x180e1cb90
   180d42c0b:	49 8d 96 20 01 00 00 	lea    rdx,[r14+0x120]
   180d42c12:	4c 8d 45 c0          	lea    r8,[rbp-0x40]
   180d42c16:	48 8d 0d 83 42 9f 02 	lea    rcx,[rip+0x29f4283]        # 0x183736ea0
   180d42c1d:	f2 0f 10 00          	movsd  xmm0,QWORD PTR [rax]
   180d42c21:	f2 41 0f 11 86 28 01 	movsd  QWORD PTR [r14+0x128],xmm0
   180d42c28:	00 00 
   180d42c2a:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
   180d42c2d:	41 89 86 30 01 00 00 	mov    DWORD PTR [r14+0x130],eax
   180d42c34:	4c 89 7d c8          	mov    QWORD PTR [rbp-0x38],r15
   180d42c38:	4c 89 7d d0          	mov    QWORD PTR [rbp-0x30],r15
   180d42c3c:	44 89 7d c0          	mov    DWORD PTR [rbp-0x40],r15d
   180d42c40:	e8 2b 1b ff ff       	call   0x180d34770
   180d42c45:	49 8b ce             	mov    rcx,r14
   180d42c48:	e8 73 ac 9a ff       	call   0x1806ed8c0
   180d42c4d:	48 8b bc 24 90 00 00 	mov    rdi,QWORD PTR [rsp+0x90]
   180d42c54:	00 
   180d42c55:	48 8b c8             	mov    rcx,rax
   180d42c58:	48 8b b4 24 88 00 00 	mov    rsi,QWORD PTR [rsp+0x88]
   180d42c5f:	00 
   180d42c60:	48 85 c0             	test   rax,rax
   180d42c63:	74 0d                	je     0x180d42c72

bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180d42c65 <.text+0xd41c65>:
   180d42c65:	0f b6 80 f1 02 00 00 	movzx  eax,BYTE PTR [rax+0x2f1]
   180d42c6c:	fe c8                	dec    al
   180d42c6e:	3c 01                	cmp    al,0x1
   180d42c70:	76 03                	jbe    0x180d42c75
   180d42c72:	49 8b cf             	mov    rcx,r15
   180d42c75:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d42c78:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
   180d42c7c:	ff 90 d8 0f 00 00    	call   QWORD PTR [rax+0xfd8]
   180d42c82:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
   180d42c85:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
   180d42c89:	44 89 7d c0          	mov    DWORD PTR [rbp-0x40],r15d
   180d42c8d:	a9 00 00 00 c0       	test   eax,0xc0000000
   180d42c92:	75 3f                	jne    0x180d42cd3
   180d42c94:	48 85 d2             	test   rdx,rdx
   180d42c97:	74 1a                	je     0x180d42cb3
   180d42c99:	48 8b 05 78 08 c6 01 	mov    rax,QWORD PTR [rip+0x1c60878]        # 0x1829a3518
   180d42ca0:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d42ca3:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d42ca6:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180d42ca9:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
   180d42cac:	49 8b d7             	mov    rdx,r15
   180d42caf:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
   180d42cb3:	44 89 7d d0          	mov    DWORD PTR [rbp-0x30],r15d
   180d42cb7:	a9 00 00 00 c0       	test   eax,0xc0000000
   180d42cbc:	75 15                	jne    0x180d42cd3
   180d42cbe:	48 85 d2             	test   rdx,rdx
   180d42cc1:	74 10                	je     0x180d42cd3
   180d42cc3:	48 8b 05 4e 08 c6 01 	mov    rax,QWORD PTR [rip+0x1c6084e]        # 0x1829a3518
   180d42cca:	48 8b 08             	mov    rcx,QWORD PTR [rax]
   180d42ccd:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180d42cd0:	ff 50 18             	call   QWORD PTR [rax+0x18]
   180d42cd3:	ff d3                	call   rbx
   180d42cd5:	48 8b 9c 24 98 00 00 	mov    rbx,QWORD PTR [rsp+0x98]
   180d42cdc:	00 
   180d42cdd:	48 83 c4 60          	add    rsp,0x60
   180d42ce1:	41 5f                	pop    r15
   180d42ce3:	41 5e                	pop    r14
   180d42ce5:	5d                   	pop    rbp
   180d42ce6:	c3                   	ret

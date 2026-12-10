
bot-6883/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

0000000180696ac0 <.text+0x695ac0>:
   180696ac0:	48 89 5c 24 18       	mov    QWORD PTR [rsp+0x18],rbx
   180696ac5:	48 89 74 24 20       	mov    QWORD PTR [rsp+0x20],rsi
   180696aca:	57                   	push   rdi
   180696acb:	41 56                	push   r14
   180696acd:	41 57                	push   r15
   180696acf:	48 83 ec 70          	sub    rsp,0x70
   180696ad3:	8b 9a 70 01 00 00    	mov    ebx,DWORD PTR [rdx+0x170]
   180696ad9:	4d 8b f1             	mov    r14,r9
   180696adc:	4c 8b 89 98 00 00 00 	mov    r9,QWORD PTR [rcx+0x98]
   180696ae3:	4c 8b f9             	mov    r15,rcx
   180696ae6:	8b f3                	mov    esi,ebx
   180696ae8:	49 8b ce             	mov    rcx,r14
   180696aeb:	c1 ee 1d             	shr    esi,0x1d
   180696aee:	48 8b fa             	mov    rdi,rdx
   180696af1:	40 80 e6 01          	and    sil,0x1
   180696af5:	e8 b6 48 01 00       	call   0x1806ab3b0
   180696afa:	0f ba e3 1b          	bt     ebx,0x1b
   180696afe:	0f 82 dd 01 00 00    	jb     0x180696ce1
   180696b04:	84 c0                	test   al,al
   180696b06:	0f 85 9a 01 00 00    	jne    0x180696ca6
   180696b0c:	40 84 f6             	test   sil,sil
   180696b0f:	74 48                	je     0x180696b59
   180696b11:	4d 85 f6             	test   r14,r14
   180696b14:	74 0e                	je     0x180696b24
   180696b16:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180696b19:	ba 01 00 00 00       	mov    edx,0x1
   180696b1e:	49 8b ce             	mov    rcx,r14
   180696b21:	ff 50 20             	call   QWORD PTR [rax+0x20]
   180696b24:	41 80 bf 78 09 00 00 	cmp    BYTE PTR [r15+0x978],0x0
   180696b2b:	00 
   180696b2c:	49 c7 87 28 05 00 00 	mov    QWORD PTR [r15+0x528],0x0
   180696b33:	00 00 00 00 
   180696b37:	0f 85 9d 01 00 00    	jne    0x180696cda
   180696b3d:	0f b7 97 58 02 00 00 	movzx  edx,WORD PTR [rdi+0x258]
   180696b44:	45 33 c0             	xor    r8d,r8d
   180696b47:	49 8b cf             	mov    rcx,r15
   180696b4a:	e8 51 f7 ff ff       	call   0x1806962a0
   180696b4f:	b8 02 00 00 00       	mov    eax,0x2
   180696b54:	e9 91 01 00 00       	jmp    0x180696cea
   180696b59:	8b 87 70 01 00 00    	mov    eax,DWORD PTR [rdi+0x170]
   180696b5f:	c1 e8 11             	shr    eax,0x11
   180696b62:	48 89 ac 24 98 00 00 	mov    QWORD PTR [rsp+0x98],rbp
   180696b69:	00 
   180696b6a:	a8 01                	test   al,0x1
   180696b6c:	75 54                	jne    0x180696bc2
   180696b6e:	48 8b 47 08          	mov    rax,QWORD PTR [rdi+0x8]
   180696b72:	4c 8d 87 a0 01 00 00 	lea    r8,[rdi+0x1a0]
   180696b79:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   180696b7d:	48 8d 94 24 90 00 00 	lea    rdx,[rsp+0x90]
   180696b84:	00 
   180696b85:	48 89 84 24 90 00 00 	mov    QWORD PTR [rsp+0x90],rax
   180696b8c:	00 
   180696b8d:	e8 6e 87 f6 ff       	call   0x1805ff300
   180696b92:	84 c0                	test   al,al
   180696b94:	75 2c                	jne    0x180696bc2
   180696b96:	48 8b 47 08          	mov    rax,QWORD PTR [rdi+0x8]
   180696b9a:	4c 8d 87 a0 01 00 00 	lea    r8,[rdi+0x1a0]
   180696ba1:	f3 0f 10 1d 13 4b 36 	movss  xmm3,DWORD PTR [rip+0x2364b13]        # 0x1829fb6bc
   180696ba8:	02 
   180696ba9:	48 8d 94 24 90 00 00 	lea    rdx,[rsp+0x90]
   180696bb0:	00 
   180696bb1:	49 8b 4f 38          	mov    rcx,QWORD PTR [r15+0x38]
   180696bb5:	48 89 84 24 90 00 00 	mov    QWORD PTR [rsp+0x90],rax
   180696bbc:	00 
   180696bbd:	e8 9e da f7 ff       	call   0x180614660
   180696bc2:	8b 87 70 01 00 00    	mov    eax,DWORD PTR [rdi+0x170]
   180696bc8:	c1 e8 0e             	shr    eax,0xe
   180696bcb:	a8 01                	test   al,0x1
   180696bcd:	74 46                	je     0x180696c15
   180696bcf:	49 8b bf 98 00 00 00 	mov    rdi,QWORD PTR [r15+0x98]
   180696bd6:	48 8b cf             	mov    rcx,rdi
   180696bd9:	48 8b 07             	mov    rax,QWORD PTR [rdi]
   180696bdc:	ff 50 30             	call   QWORD PTR [rax+0x30]
   180696bdf:	49 8b 8f 98 00 00 00 	mov    rcx,QWORD PTR [r15+0x98]
   180696be6:	8b d8                	mov    ebx,eax
   180696be8:	48 8b 11             	mov    rdx,QWORD PTR [rcx]
   180696beb:	4c 8b 42 28          	mov    r8,QWORD PTR [rdx+0x28]
   180696bef:	48 8d 94 24 90 00 00 	lea    rdx,[rsp+0x90]
   180696bf6:	00 
   180696bf7:	41 ff d0             	call   r8
   180696bfa:	44 8b cb             	mov    r9d,ebx
   180696bfd:	c7 44 24 20 02 00 00 	mov    DWORD PTR [rsp+0x20],0x2
   180696c04:	00 
   180696c05:	4c 8b c0             	mov    r8,rax
   180696c08:	ba 02 00 00 00       	mov    edx,0x2
   180696c0d:	48 8b cf             	mov    rcx,rdi
   180696c10:	e8 3b 60 04 00       	call   0x1806dcc50
   180696c15:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180696c18:	48 8d 94 24 90 00 00 	lea    rdx,[rsp+0x90]
   180696c1f:	00 
   180696c20:	49 8b 6f 38          	mov    rbp,QWORD PTR [r15+0x38]
   180696c24:	49 8b ce             	mov    rcx,r14
   180696c27:	ff 50 28             	call   QWORD PTR [rax+0x28]
   180696c2a:	49 8b 16             	mov    rdx,QWORD PTR [r14]
   180696c2d:	49 8b ce             	mov    rcx,r14
   180696c30:	48 8b d8             	mov    rbx,rax
   180696c33:	ff 52 30             	call   QWORD PTR [rdx+0x30]
   180696c36:	49 8b 16             	mov    rdx,QWORD PTR [r14]
   180696c39:	49 8b ce             	mov    rcx,r14
   180696c3c:	8b f0                	mov    esi,eax
   180696c3e:	ff 52 58             	call   QWORD PTR [rdx+0x58]
   180696c41:	48 8b 1b             	mov    rbx,QWORD PTR [rbx]
   180696c44:	b9 20 00 00 00       	mov    ecx,0x20
   180696c49:	0f b7 f8             	movzx  edi,ax
   180696c4c:	e8 8f 57 a0 01       	call   0x18209c3e0
   180696c51:	48 8d 0d c8 62 4a 02 	lea    rcx,[rip+0x24a62c8]        # 0x182b3cf20
   180696c58:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   180696c5d:	48 89 08             	mov    QWORD PTR [rax],rcx
   180696c60:	48 8b cd             	mov    rcx,rbp
   180696c63:	4c 89 78 08          	mov    QWORD PTR [rax+0x8],r15
   180696c67:	48 89 58 10          	mov    QWORD PTR [rax+0x10],rbx
   180696c6b:	89 70 18             	mov    DWORD PTR [rax+0x18],esi
   180696c6e:	66 89 78 1c          	mov    WORD PTR [rax+0x1c],di
   180696c72:	48 89 44 24 68       	mov    QWORD PTR [rsp+0x68],rax
   180696c77:	e8 24 93 f5 ff       	call   0x1805effa0
   180696c7c:	48 8b 4c 24 68       	mov    rcx,QWORD PTR [rsp+0x68]
   180696c81:	48 8b ac 24 98 00 00 	mov    rbp,QWORD PTR [rsp+0x98]
   180696c88:	00 
   180696c89:	48 85 c9             	test   rcx,rcx
   180696c8c:	74 4c                	je     0x180696cda
   180696c8e:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   180696c91:	48 8d 54 24 30       	lea    rdx,[rsp+0x30]
   180696c96:	48 3b ca             	cmp    rcx,rdx
   180696c99:	0f 95 c2             	setne  dl
   180696c9c:	ff 50 20             	call   QWORD PTR [rax+0x20]
   180696c9f:	b8 02 00 00 00       	mov    eax,0x2
   180696ca4:	eb 44                	jmp    0x180696cea
   180696ca6:	49 8b d6             	mov    rdx,r14
   180696ca9:	49 8b cf             	mov    rcx,r15
   180696cac:	e8 8f 13 00 00       	call   0x180698040
   180696cb1:	83 f8 02             	cmp    eax,0x2
   180696cb4:	75 2b                	jne    0x180696ce1
   180696cb6:	40 84 f6             	test   sil,sil
   180696cb9:	74 1f                	je     0x180696cda
   180696cbb:	4d 85 f6             	test   r14,r14
   180696cbe:	74 0f                	je     0x180696ccf
   180696cc0:	4d 8b 06             	mov    r8,QWORD PTR [r14]
   180696cc3:	ba 01 00 00 00       	mov    edx,0x1
   180696cc8:	49 8b ce             	mov    rcx,r14
   180696ccb:	41 ff 50 20          	call   QWORD PTR [r8+0x20]
   180696ccf:	49 c7 87 28 05 00 00 	mov    QWORD PTR [r15+0x528],0x0
   180696cd6:	00 00 00 00 
   180696cda:	b8 02 00 00 00       	mov    eax,0x2
   180696cdf:	eb 09                	jmp    0x180696cea
   180696ce1:	49 8b 06             	mov    rax,QWORD PTR [r14]
   180696ce4:	49 8b ce             	mov    rcx,r14
   180696ce7:	ff 50 40             	call   QWORD PTR [rax+0x40]
   180696cea:	4c 8d 5c 24 70       	lea    r11,[rsp+0x70]
   180696cef:	49 8b 5b 30          	mov    rbx,QWORD PTR [r11+0x30]
   180696cf3:	49 8b 73 38          	mov    rsi,QWORD PTR [r11+0x38]
   180696cf7:	49 8b e3             	mov    rsp,r11
   180696cfa:	41 5f                	pop    r15
   180696cfc:	41 5e                	pop    r14
   180696cfe:	5f                   	pop    rdi
   180696cff:	c3                   	ret

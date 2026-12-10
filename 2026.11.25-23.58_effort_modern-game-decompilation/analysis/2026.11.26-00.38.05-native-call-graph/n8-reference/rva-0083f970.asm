
bot/server/game/citadel/bin/win64/server.dll:     file format pei-x86-64


Disassembly of section .text:

000000018083f970 <.text+0x83e970>:
   18083f970:	48 89 5c 24 10       	mov    QWORD PTR [rsp+0x10],rbx
   18083f975:	57                   	push   rdi
   18083f976:	48 83 ec 20          	sub    rsp,0x20
   18083f97a:	48 8b 05 b7 2b 42 03 	mov    rax,QWORD PTR [rip+0x3422bb7]        # 0x183c62538
   18083f981:	48 8b f9             	mov    rdi,rcx
   18083f984:	48 8b da             	mov    rbx,rdx
   18083f987:	48 c7 44 24 40 00 00 	mov    QWORD PTR [rsp+0x40],0x0
   18083f98e:	00 00 
   18083f990:	8b 48 58             	mov    ecx,DWORD PTR [rax+0x58]
   18083f993:	85 c9                	test   ecx,ecx
   18083f995:	78 26                	js     0x18083f9bd
   18083f997:	74 0c                	je     0x18083f9a5
   18083f999:	48 8b 05 d0 2f 42 03 	mov    rax,QWORD PTR [rip+0x3422fd0]        # 0x183c62970
   18083f9a0:	83 f9 01             	cmp    ecx,0x1
   18083f9a3:	74 07                	je     0x18083f9ac
   18083f9a5:	48 8b 05 cc 2f 42 03 	mov    rax,QWORD PTR [rip+0x3422fcc]        # 0x183c62978
   18083f9ac:	48 89 02             	mov    QWORD PTR [rdx],rax
   18083f9af:	48 8b c3             	mov    rax,rbx
   18083f9b2:	48 8b 5c 24 38       	mov    rbx,QWORD PTR [rsp+0x38]
   18083f9b7:	48 83 c4 20          	add    rsp,0x20
   18083f9bb:	5f                   	pop    rdi
   18083f9bc:	c3                   	ret
   18083f9bd:	48 8b 8f 70 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1870]
   18083f9c4:	e8 e7 a8 fd ff       	call   0x18081a2b0
   18083f9c9:	84 c0                	test   al,al
   18083f9cb:	74 18                	je     0x18083f9e5
   18083f9cd:	48 8b 05 1c 2f 42 03 	mov    rax,QWORD PTR [rip+0x3422f1c]        # 0x183c628f0
   18083f9d4:	48 89 03             	mov    QWORD PTR [rbx],rax
   18083f9d7:	48 8b c3             	mov    rax,rbx
   18083f9da:	48 8b 5c 24 38       	mov    rbx,QWORD PTR [rsp+0x38]
   18083f9df:	48 83 c4 20          	add    rsp,0x20
   18083f9e3:	5f                   	pop    rdi
   18083f9e4:	c3                   	ret
   18083f9e5:	48 8b 05 1c 0e ae 03 	mov    rax,QWORD PTR [rip+0x3ae0e1c]        # 0x184320808
   18083f9ec:	83 b8 fc 00 00 00 06 	cmp    DWORD PTR [rax+0xfc],0x6
   18083f9f3:	74 d8                	je     0x18083f9cd
   18083f9f5:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   18083f9fc:	48 8b 01             	mov    rax,QWORD PTR [rcx]
   18083f9ff:	ff 90 30 05 00 00    	call   QWORD PTR [rax+0x530]
   18083fa05:	84 c0                	test   al,al
   18083fa07:	74 c4                	je     0x18083f9cd
   18083fa09:	80 bf 98 18 00 00 00 	cmp    BYTE PTR [rdi+0x1898],0x0
   18083fa10:	74 18                	je     0x18083fa2a
   18083fa12:	48 8b 05 e7 2e 42 03 	mov    rax,QWORD PTR [rip+0x3422ee7]        # 0x183c62900
   18083fa19:	48 89 03             	mov    QWORD PTR [rbx],rax
   18083fa1c:	48 8b c3             	mov    rax,rbx
   18083fa1f:	48 8b 5c 24 38       	mov    rbx,QWORD PTR [rsp+0x38]
   18083fa24:	48 83 c4 20          	add    rsp,0x20
   18083fa28:	5f                   	pop    rdi
   18083fa29:	c3                   	ret
   18083fa2a:	48 8b 8f 70 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1870]
   18083fa31:	e8 8a 17 00 00       	call   0x1808411c0
   18083fa36:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   18083fa3d:	ba 34 00 00 00       	mov    edx,0x34
   18083fa42:	e8 a9 08 5e 00       	call   0x180e202f0
   18083fa47:	84 c0                	test   al,al
   18083fa49:	74 1d                	je     0x18083fa68
   18083fa4b:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   18083fa52:	e8 09 2d f4 ff       	call   0x180782760
   18083fa57:	f3 0f 10 0d 0d 50 2d 	movss  xmm1,DWORD PTR [rip+0x22d500d]        # 0x182b14a6c
   18083fa5e:	02 
   18083fa5f:	0f 2f c8             	comiss xmm1,xmm0
   18083fa62:	0f 87 65 ff ff ff    	ja     0x18083f9cd
   18083fa68:	48 89 74 24 30       	mov    QWORD PTR [rsp+0x30],rsi
   18083fa6d:	4c 8d 44 24 40       	lea    r8,[rsp+0x40]
   18083fa72:	48 8d b7 14 17 00 00 	lea    rsi,[rdi+0x1714]
   18083fa79:	48 8b cf             	mov    rcx,rdi
   18083fa7c:	48 8b d6             	mov    rdx,rsi
   18083fa7f:	e8 5c 57 fb ff       	call   0x1807f51e0
   18083fa84:	84 c0                	test   al,al
   18083fa86:	74 11                	je     0x18083fa99
   18083fa88:	48 8b 44 24 40       	mov    rax,QWORD PTR [rsp+0x40]
   18083fa8d:	c6 87 20 17 00 00 01 	mov    BYTE PTR [rdi+0x1720],0x1
   18083fa94:	e9 1c 01 00 00       	jmp    0x18083fbb5
   18083fa99:	66 83 bf 90 18 00 00 	cmp    WORD PTR [rdi+0x1890],0xffff
   18083faa0:	ff 
   18083faa1:	74 0c                	je     0x18083faaf
   18083faa3:	48 8b 05 66 2e 42 03 	mov    rax,QWORD PTR [rip+0x3422e66]        # 0x183c62910
   18083faaa:	e9 06 01 00 00       	jmp    0x18083fbb5
   18083faaf:	48 8b d6             	mov    rdx,rsi
   18083fab2:	48 8b cf             	mov    rcx,rdi
   18083fab5:	e8 16 3e fb ff       	call   0x1807f38d0
   18083faba:	84 c0                	test   al,al
   18083fabc:	74 0c                	je     0x18083faca
   18083fabe:	48 8b 05 83 2e 42 03 	mov    rax,QWORD PTR [rip+0x3422e83]        # 0x183c62948
   18083fac5:	e9 eb 00 00 00       	jmp    0x18083fbb5
   18083faca:	48 8b 8f 68 18 00 00 	mov    rcx,QWORD PTR [rdi+0x1868]
   18083fad1:	ba 59 00 00 00       	mov    edx,0x59
   18083fad6:	e8 15 08 5e 00       	call   0x180e202f0
   18083fadb:	84 c0                	test   al,al
   18083fadd:	74 0c                	je     0x18083faeb
   18083fadf:	48 8b 05 52 2e 42 03 	mov    rax,QWORD PTR [rip+0x3422e52]        # 0x183c62938
   18083fae6:	e9 ca 00 00 00       	jmp    0x18083fbb5
   18083faeb:	48 8b d6             	mov    rdx,rsi
   18083faee:	48 8b cf             	mov    rcx,rdi
   18083faf1:	e8 7a 5e fb ff       	call   0x1807f5970
   18083faf6:	84 c0                	test   al,al
   18083faf8:	74 13                	je     0x18083fb0d
   18083fafa:	c6 87 20 17 00 00 00 	mov    BYTE PTR [rdi+0x1720],0x0
   18083fb01:	48 8b 05 38 2e 42 03 	mov    rax,QWORD PTR [rip+0x3422e38]        # 0x183c62940
   18083fb08:	e9 a8 00 00 00       	jmp    0x18083fbb5
   18083fb0d:	48 8b d6             	mov    rdx,rsi
   18083fb10:	48 8b cf             	mov    rcx,rdi
   18083fb13:	e8 68 5c fb ff       	call   0x1807f5780
   18083fb18:	84 c0                	test   al,al
   18083fb1a:	74 0c                	je     0x18083fb28
   18083fb1c:	48 8b 05 3d 2e 42 03 	mov    rax,QWORD PTR [rip+0x3422e3d]        # 0x183c62960
   18083fb23:	e9 8d 00 00 00       	jmp    0x18083fbb5
   18083fb28:	48 8b d6             	mov    rdx,rsi
   18083fb2b:	48 8b cf             	mov    rcx,rdi
   18083fb2e:	e8 8d 37 fb ff       	call   0x1807f32c0
   18083fb33:	84 c0                	test   al,al
   18083fb35:	74 09                	je     0x18083fb40
   18083fb37:	48 8b 05 2a 2e 42 03 	mov    rax,QWORD PTR [rip+0x3422e2a]        # 0x183c62968
   18083fb3e:	eb 75                	jmp    0x18083fbb5
   18083fb40:	48 8b d6             	mov    rdx,rsi
   18083fb43:	48 8b cf             	mov    rcx,rdi
   18083fb46:	e8 05 35 fb ff       	call   0x1807f3050
   18083fb4b:	84 c0                	test   al,al
   18083fb4d:	74 09                	je     0x18083fb58
   18083fb4f:	48 8b 05 b2 2d 42 03 	mov    rax,QWORD PTR [rip+0x3422db2]        # 0x183c62908
   18083fb56:	eb 5d                	jmp    0x18083fbb5
   18083fb58:	48 8b 87 70 18 00 00 	mov    rax,QWORD PTR [rdi+0x1870]
   18083fb5f:	83 b8 98 49 00 00 02 	cmp    DWORD PTR [rax+0x4998],0x2
   18083fb66:	75 18                	jne    0x18083fb80
   18083fb68:	48 8b d6             	mov    rdx,rsi
   18083fb6b:	48 8b cf             	mov    rcx,rdi
   18083fb6e:	e8 2d 54 fb ff       	call   0x1807f4fa0
   18083fb73:	84 c0                	test   al,al
   18083fb75:	74 09                	je     0x18083fb80
   18083fb77:	48 8b 05 9a 2d 42 03 	mov    rax,QWORD PTR [rip+0x3422d9a]        # 0x183c62918
   18083fb7e:	eb 35                	jmp    0x18083fbb5
   18083fb80:	48 8b d6             	mov    rdx,rsi
   18083fb83:	48 8b cf             	mov    rcx,rdi
   18083fb86:	e8 15 59 fb ff       	call   0x1807f54a0
   18083fb8b:	84 c0                	test   al,al
   18083fb8d:	74 09                	je     0x18083fb98
   18083fb8f:	48 8b 05 c2 2d 42 03 	mov    rax,QWORD PTR [rip+0x3422dc2]        # 0x183c62958
   18083fb96:	eb 1d                	jmp    0x18083fbb5
   18083fb98:	48 8b d6             	mov    rdx,rsi
   18083fb9b:	48 8b cf             	mov    rcx,rdi
   18083fb9e:	e8 fd 53 fb ff       	call   0x1807f4fa0
   18083fba3:	84 c0                	test   al,al
   18083fba5:	48 8b 05 84 2d 42 03 	mov    rax,QWORD PTR [rip+0x3422d84]        # 0x183c62930
   18083fbac:	75 07                	jne    0x18083fbb5
   18083fbae:	48 8b 05 43 2d 42 03 	mov    rax,QWORD PTR [rip+0x3422d43]        # 0x183c628f8
   18083fbb5:	48 89 03             	mov    QWORD PTR [rbx],rax
   18083fbb8:	48 8b c3             	mov    rax,rbx
   18083fbbb:	48 8b 5c 24 38       	mov    rbx,QWORD PTR [rsp+0x38]
   18083fbc0:	48 8b 74 24 30       	mov    rsi,QWORD PTR [rsp+0x30]
   18083fbc5:	48 83 c4 20          	add    rsp,0x20
   18083fbc9:	5f                   	pop    rdi
   18083fbca:	c3                   	ret

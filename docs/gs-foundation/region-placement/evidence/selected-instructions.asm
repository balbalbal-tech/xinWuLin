; Static decoded ELF only: <input>/SO2GameSvrD.decoder-verified.elf
; SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
; Nearest-symbol offsets omitted because they are not method identities.

; complete region coordinate assignment [0x6cde00,0x6cdf44)
  6cde00:	55                   	push   rbp
  6cde01:	48 89 e5             	mov    rbp,rsp
  6cde04:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6cde08:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6cde0b:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  6cde0e:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cde11:	0f b7 d0             	movzx  edx,ax
  6cde14:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cde17:	c1 e0 10             	shl    eax,0x10
  6cde1a:	09 d0                	or     eax,edx
  6cde1c:	89 c2                	mov    edx,eax
  6cde1e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde22:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  6cde25:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cde28:	89 c2                	mov    edx,eax
  6cde2a:	c1 e2 09             	shl    edx,0x9
  6cde2d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde31:	89 90 68 01 00 00    	mov    DWORD PTR [rax+0x168],edx
  6cde37:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cde3a:	89 c2                	mov    edx,eax
  6cde3c:	c1 e2 0a             	shl    edx,0xa
  6cde3f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde43:	89 90 6c 01 00 00    	mov    DWORD PTR [rax+0x16c],edx
  6cde49:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cde4c:	0f b7 d0             	movzx  edx,ax
  6cde4f:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cde52:	83 c0 01             	add    eax,0x1
  6cde55:	c1 e0 10             	shl    eax,0x10
  6cde58:	09 d0                	or     eax,edx
  6cde5a:	89 c2                	mov    edx,eax
  6cde5c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde60:	89 90 48 01 00 00    	mov    DWORD PTR [rax+0x148],edx
  6cde66:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cde69:	83 e8 01             	sub    eax,0x1
  6cde6c:	0f b7 d0             	movzx  edx,ax
  6cde6f:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cde72:	83 c0 01             	add    eax,0x1
  6cde75:	c1 e0 10             	shl    eax,0x10
  6cde78:	09 d0                	or     eax,edx
  6cde7a:	89 c2                	mov    edx,eax
  6cde7c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde80:	89 90 4c 01 00 00    	mov    DWORD PTR [rax+0x14c],edx
  6cde86:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cde89:	83 e8 01             	sub    eax,0x1
  6cde8c:	0f b7 d0             	movzx  edx,ax
  6cde8f:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cde92:	c1 e0 10             	shl    eax,0x10
  6cde95:	09 d0                	or     eax,edx
  6cde97:	89 c2                	mov    edx,eax
  6cde99:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde9d:	89 90 50 01 00 00    	mov    DWORD PTR [rax+0x150],edx
  6cdea3:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdea6:	83 e8 01             	sub    eax,0x1
  6cdea9:	0f b7 d0             	movzx  edx,ax
  6cdeac:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdeaf:	83 e8 01             	sub    eax,0x1
  6cdeb2:	c1 e0 10             	shl    eax,0x10
  6cdeb5:	09 d0                	or     eax,edx
  6cdeb7:	89 c2                	mov    edx,eax
  6cdeb9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdebd:	89 90 54 01 00 00    	mov    DWORD PTR [rax+0x154],edx
  6cdec3:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdec6:	0f b7 d0             	movzx  edx,ax
  6cdec9:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdecc:	83 e8 01             	sub    eax,0x1
  6cdecf:	c1 e0 10             	shl    eax,0x10
  6cded2:	09 d0                	or     eax,edx
  6cded4:	89 c2                	mov    edx,eax
  6cded6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdeda:	89 90 58 01 00 00    	mov    DWORD PTR [rax+0x158],edx
  6cdee0:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdee3:	83 c0 01             	add    eax,0x1
  6cdee6:	0f b7 d0             	movzx  edx,ax
  6cdee9:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdeec:	83 e8 01             	sub    eax,0x1
  6cdeef:	c1 e0 10             	shl    eax,0x10
  6cdef2:	09 d0                	or     eax,edx
  6cdef4:	89 c2                	mov    edx,eax
  6cdef6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdefa:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  6cdf00:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdf03:	83 c0 01             	add    eax,0x1
  6cdf06:	0f b7 d0             	movzx  edx,ax
  6cdf09:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdf0c:	c1 e0 10             	shl    eax,0x10
  6cdf0f:	09 d0                	or     eax,edx
  6cdf11:	89 c2                	mov    edx,eax
  6cdf13:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdf17:	89 90 60 01 00 00    	mov    DWORD PTR [rax+0x160],edx
  6cdf1d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdf20:	83 c0 01             	add    eax,0x1
  6cdf23:	0f b7 d0             	movzx  edx,ax
  6cdf26:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdf29:	83 c0 01             	add    eax,0x1
  6cdf2c:	c1 e0 10             	shl    eax,0x10
  6cdf2f:	09 d0                	or     eax,edx
  6cdf31:	89 c2                	mov    edx,eax
  6cdf33:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdf37:	89 90 64 01 00 00    	mov    DWORD PTR [rax+0x164],edx
  6cdf3d:	b8 01 00 00 00       	mov    eax,0x1
  6cdf42:	c9                   	leave
  6cdf43:	c3                   	ret

; world rect origin and dimensions [0x6da825,0x6da8a3)
  6da825:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6da829:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da82c:	48 83 e8 80          	sub    rax,0xffffffffffffff80
  6da830:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da833:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  6da837:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  6da83b:	41 b8 04 00 00 00    	mov    r8d,0x4
  6da841:	48 89 d1             	mov    rcx,rdx
  6da844:	48 8d 15 6d 52 cf 00 	lea    rdx,[rip+0xcf526d]        # 13cfab8
  6da84b:	48 8d 35 61 52 cf 00 	lea    rsi,[rip+0xcf5261]        # 13cfab3
  6da852:	48 89 df             	mov    rdi,rbx
  6da855:	ff d0                	call   rax
  6da857:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6da85a:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da861:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  6da864:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  6da867:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da86e:	89 50 30             	mov    DWORD PTR [rax+0x30],edx
  6da871:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  6da874:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  6da877:	89 d1                	mov    ecx,edx
  6da879:	29 c1                	sub    ecx,eax
  6da87b:	89 c8                	mov    eax,ecx
  6da87d:	8d 50 01             	lea    edx,[rax+0x1]
  6da880:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da887:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
  6da88a:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  6da88d:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  6da890:	89 d1                	mov    ecx,edx
  6da892:	29 c1                	sub    ecx,eax
  6da894:	89 c8                	mov    eax,ecx
  6da896:	8d 50 01             	lea    edx,[rax+0x1]
  6da899:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da8a0:	89 50 24             	mov    DWORD PTR [rax+0x24],edx

; caller arithmetic assignment reset and index store [0x6daa0f,0x6daabf)
  6daa0f:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6daa16:	48 89 c7             	mov    rdi,rax
  6daa19:	e8 85 b5 87 00       	call   f55fa3
  6daa1e:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daa25:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6daa28:	0f af 45 bc          	imul   eax,DWORD PTR [rbp-0x44]
  6daa2c:	03 45 b8             	add    eax,DWORD PTR [rbp-0x48]
  6daa2f:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  6daa32:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daa39:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6daa3c:	89 c2                	mov    edx,eax
  6daa3e:	03 55 bc             	add    edx,DWORD PTR [rbp-0x44]
  6daa41:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daa48:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6daa4b:	03 45 b8             	add    eax,DWORD PTR [rbp-0x48]
  6daa4e:	48 8b 8d 88 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x278]
  6daa55:	48 8b 59 18          	mov    rbx,QWORD PTR [rcx+0x18]
  6daa59:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  6daa5c:	48 63 c9             	movsxd rcx,ecx
  6daa5f:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  6daa66:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6daa6a:	89 c6                	mov    esi,eax
  6daa6c:	48 89 cf             	mov    rdi,rcx
  6daa6f:	e8 8c 33 ff ff       	call   6cde00
  6daa74:	85 c0                	test   eax,eax
  6daa76:	0f 95 c0             	setne  al
  6daa79:	84 c0                	test   al,al
  6daa7b:	74 42                	je     6daabf
  6daa7d:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daa84:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6daa88:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6daa8b:	48 98                	cdqe
  6daa8d:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6daa94:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6daa98:	48 89 c7             	mov    rdi,rax
  6daa9b:	e8 d4 32 ff ff       	call   6cdd74
  6daaa0:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daaa7:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6daaab:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6daaae:	48 98                	cdqe
  6daab0:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6daab7:	48 01 c2             	add    rdx,rax
  6daaba:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6daabd:	89 02                	mov    DWORD PTR [rdx],eax

; neighbor packed identifiers to indices separate loop [0x6daabf,0x6dac07)
  6daabf:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  6daac6:	e9 2d 01 00 00       	jmp    6dabf8
  6daacb:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daad2:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6daad6:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6daad9:	48 98                	cdqe
  6daadb:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6daae2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6daae6:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6daae9:	48 63 d2             	movsxd rdx,edx
  6daaec:	48 83 c2 50          	add    rdx,0x50
  6daaf0:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6daaf4:	89 c2                	mov    edx,eax
  6daaf6:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daafd:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6dab00:	89 d1                	mov    ecx,edx
  6dab02:	66 29 c1             	sub    cx,ax
  6dab05:	89 c8                	mov    eax,ecx
  6dab07:	66 89 45 c8          	mov    WORD PTR [rbp-0x38],ax
  6dab0b:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dab12:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dab16:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6dab19:	48 98                	cdqe
  6dab1b:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dab22:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6dab26:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6dab29:	48 63 d2             	movsxd rdx,edx
  6dab2c:	48 83 c2 50          	add    rdx,0x50
  6dab30:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6dab34:	c1 e8 10             	shr    eax,0x10
  6dab37:	89 c2                	mov    edx,eax
  6dab39:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dab40:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6dab43:	89 d1                	mov    ecx,edx
  6dab45:	66 29 c1             	sub    cx,ax
  6dab48:	89 c8                	mov    eax,ecx
  6dab4a:	66 89 45 ca          	mov    WORD PTR [rbp-0x36],ax
  6dab4e:	66 83 7d c8 00       	cmp    WORD PTR [rbp-0x38],0x0
  6dab53:	78 2b                	js     6dab80
  6dab55:	66 83 7d ca 00       	cmp    WORD PTR [rbp-0x36],0x0
  6dab5a:	78 24                	js     6dab80
  6dab5c:	0f bf 55 c8          	movsx  edx,WORD PTR [rbp-0x38]
  6dab60:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dab67:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6dab6a:	39 c2                	cmp    edx,eax
  6dab6c:	7d 12                	jge    6dab80
  6dab6e:	0f bf 55 ca          	movsx  edx,WORD PTR [rbp-0x36]
  6dab72:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dab79:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6dab7c:	39 c2                	cmp    edx,eax
  6dab7e:	7c 2f                	jl     6dabaf
  6dab80:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dab87:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dab8b:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6dab8e:	48 98                	cdqe
  6dab90:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dab97:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6dab9b:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6dab9e:	48 63 d2             	movsxd rdx,edx
  6daba1:	48 83 c2 48          	add    rdx,0x48
  6daba5:	c7 44 90 08 ff ff ff 	mov    DWORD PTR [rax+rdx*4+0x8],0xffffffff
  6dabac:	ff 
  6dabad:	eb 45                	jmp    6dabf4
  6dabaf:	0f bf 55 ca          	movsx  edx,WORD PTR [rbp-0x36]
  6dabb3:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dabba:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6dabbd:	0f af d0             	imul   edx,eax
  6dabc0:	0f bf 45 c8          	movsx  eax,WORD PTR [rbp-0x38]
  6dabc4:	8d 04 02             	lea    eax,[rdx+rax*1]
  6dabc7:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  6dabca:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dabd1:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dabd5:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6dabd8:	48 98                	cdqe
  6dabda:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dabe1:	48 01 c2             	add    rdx,rax
  6dabe4:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6dabe7:	48 98                	cdqe
  6dabe9:	48 8d 48 48          	lea    rcx,[rax+0x48]
  6dabed:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6dabf0:	89 44 8a 08          	mov    DWORD PTR [rdx+rcx*4+0x8],eax
  6dabf4:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  6dabf8:	83 7d c4 07          	cmp    DWORD PTR [rbp-0x3c],0x7
  6dabfc:	0f 9e c0             	setle  al
  6dabff:	84 c0                	test   al,al
  6dac01:	0f 85 c4 fe ff ff    	jne    6daacb

; setup column and row loop gates [0x6dac07,0x6dac3f)
  6dac07:	83 45 b8 01          	add    DWORD PTR [rbp-0x48],0x1
  6dac0b:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dac12:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6dac15:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  6dac18:	0f 9f c0             	setg   al
  6dac1b:	84 c0                	test   al,al
  6dac1d:	0f 85 ec fd ff ff    	jne    6daa0f
  6dac23:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  6dac27:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dac2e:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6dac31:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  6dac34:	0f 9f c0             	setg   al
  6dac37:	84 c0                	test   al,al
  6dac39:	0f 85 c4 fd ff ff    	jne    6daa03

; later region member loading and random NPC call [0x6dac76,0x6dad38)
  6dac76:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6dac7d:	48 89 c7             	mov    rdi,rax
  6dac80:	e8 1e b3 87 00       	call   f55fa3
  6dac85:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dac8c:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6dac8f:	89 c1                	mov    ecx,eax
  6dac91:	03 4d bc             	add    ecx,DWORD PTR [rbp-0x44]
  6dac94:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dac9b:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6dac9e:	89 c2                	mov    edx,eax
  6daca0:	03 55 b8             	add    edx,DWORD PTR [rbp-0x48]
  6daca3:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dacaa:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6dacad:	48 8b 9d 88 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x278]
  6dacb4:	48 8b 73 18          	mov    rsi,QWORD PTR [rbx+0x18]
  6dacb8:	48 8b 9d 88 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x278]
  6dacbf:	8b 5b 20             	mov    ebx,DWORD PTR [rbx+0x20]
  6dacc2:	0f af 5d bc          	imul   ebx,DWORD PTR [rbp-0x44]
  6dacc6:	03 5d b8             	add    ebx,DWORD PTR [rbp-0x48]
  6dacc9:	48 63 db             	movsxd rbx,ebx
  6daccc:	48 69 db 88 1f 00 00 	imul   rbx,rbx,0x1f88
  6dacd3:	48 8d 1c 1e          	lea    rbx,[rsi+rbx*1]
  6dacd7:	89 c6                	mov    esi,eax
  6dacd9:	48 89 df             	mov    rdi,rbx
  6dacdc:	e8 63 32 ff ff       	call   6cdf44
  6dace1:	83 45 b8 01          	add    DWORD PTR [rbp-0x48],0x1
  6dace5:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dacec:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6dacef:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  6dacf2:	0f 9f c0             	setg   al
  6dacf5:	84 c0                	test   al,al
  6dacf7:	0f 85 79 ff ff ff    	jne    6dac76
  6dacfd:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  6dad01:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dad08:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6dad0b:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  6dad0e:	0f 9f c0             	setg   al
  6dad11:	84 c0                	test   al,al
  6dad13:	0f 85 54 ff ff ff    	jne    6dac6d
  6dad19:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6dad1f:	48 8b 8d 80 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x280]
  6dad26:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dad2d:	48 89 ce             	mov    rsi,rcx
  6dad30:	48 89 c7             	mov    rdi,rax
  6dad33:	e8 8a 08 00 00       	call   6db5c2

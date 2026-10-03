; Static decoded ELF only: <input>/SO2GameSvrD.decoder-verified.elf
; SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
; No nearest-symbol-offset method names assumed.

; complete bounded eight-neighbor loop [0x6daabf,0x6dac07)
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

; caller returns from assignment then resets and stores slot [0x6daa6f,0x6daabf)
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

; subsequent outer loop gates [0x6dac07,0x6dac3f)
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

; prior path-context call boundary [0x6daa0f,0x6daa1e)
  6daa0f:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6daa16:	48 89 c7             	mov    rdi,rax
  6daa19:	e8 85 b5 87 00       	call   f55fa3

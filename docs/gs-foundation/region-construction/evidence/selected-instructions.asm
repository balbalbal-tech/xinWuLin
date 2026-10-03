; Static decoded ELF only: <input>/SO2GameSvrD.decoder-verified.elf
; SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
; Nearest-symbol-offset annotations removed, not exact method names.

; complete normal region constructor [0x6cdbfc,0x6cdd73)
  6cdbfc:	55                   	push   rbp
  6cdbfd:	48 89 e5             	mov    rbp,rsp
  6cdc00:	48 83 ec 10          	sub    rsp,0x10
  6cdc04:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6cdc08:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc0c:	48 83 c0 08          	add    rax,0x8
  6cdc10:	48 89 c7             	mov    rdi,rax
  6cdc13:	e8 e2 c0 de ff       	call   4b9cfa
  6cdc18:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc1c:	48 83 c0 38          	add    rax,0x38
  6cdc20:	48 89 c7             	mov    rdi,rax
  6cdc23:	e8 d2 c0 de ff       	call   4b9cfa
  6cdc28:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc2c:	48 83 c0 68          	add    rax,0x68
  6cdc30:	48 89 c7             	mov    rdi,rax
  6cdc33:	e8 c2 c0 de ff       	call   4b9cfa
  6cdc38:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc3c:	48 05 98 00 00 00    	add    rax,0x98
  6cdc42:	48 89 c7             	mov    rdi,rax
  6cdc45:	e8 b0 c0 de ff       	call   4b9cfa
  6cdc4a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc4e:	48 05 c8 00 00 00    	add    rax,0xc8
  6cdc54:	48 89 c7             	mov    rdi,rax
  6cdc57:	e8 9e c0 de ff       	call   4b9cfa
  6cdc5c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc60:	48 05 f8 00 00 00    	add    rax,0xf8
  6cdc66:	48 89 c7             	mov    rdi,rax
  6cdc69:	e8 8c c0 de ff       	call   4b9cfa
  6cdc6e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc72:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  6cdc78:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc7c:	c7 40 04 ff ff ff ff 	mov    DWORD PTR [rax+0x4],0xffffffff
  6cdc83:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc87:	c7 80 80 1f 00 00 00 	mov    DWORD PTR [rax+0x1f80],0x0
  6cdc8e:	00 00 00 
  6cdc91:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdc95:	c7 80 70 1f 00 00 00 	mov    DWORD PTR [rax+0x1f70],0x0
  6cdc9c:	00 00 00 
  6cdc9f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdca3:	c7 80 74 1f 00 00 00 	mov    DWORD PTR [rax+0x1f74],0x0
  6cdcaa:	00 00 00 
  6cdcad:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdcb1:	c7 80 78 1f 00 00 00 	mov    DWORD PTR [rax+0x1f78],0x0
  6cdcb8:	00 00 00 
  6cdcbb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdcbf:	48 05 28 01 00 00    	add    rax,0x128
  6cdcc5:	ba 20 00 00 00       	mov    edx,0x20
  6cdcca:	be 00 00 00 00       	mov    esi,0x0
  6cdccf:	48 89 c7             	mov    rdi,rax
  6cdcd2:	e8 91 d5 d7 ff       	call   44b268
  6cdcd7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdcdb:	48 05 70 11 00 00    	add    rax,0x1170
  6cdce1:	ba 00 02 00 00       	mov    edx,0x200
  6cdce6:	be 00 00 00 00       	mov    esi,0x0
  6cdceb:	48 89 c7             	mov    rdi,rax
  6cdcee:	e8 75 d5 d7 ff       	call   44b268
  6cdcf3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdcf7:	48 05 70 13 00 00    	add    rax,0x1370
  6cdcfd:	ba 00 02 00 00       	mov    edx,0x200
  6cdd02:	be 00 00 00 00       	mov    esi,0x0
  6cdd07:	48 89 c7             	mov    rdi,rax
  6cdd0a:	e8 59 d5 d7 ff       	call   44b268
  6cdd0f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdd13:	48 05 70 15 00 00    	add    rax,0x1570
  6cdd19:	ba 00 02 00 00       	mov    edx,0x200
  6cdd1e:	be 00 00 00 00       	mov    esi,0x0
  6cdd23:	48 89 c7             	mov    rdi,rax
  6cdd26:	e8 3d d5 d7 ff       	call   44b268
  6cdd2b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdd2f:	48 05 70 17 00 00    	add    rax,0x1770
  6cdd35:	ba 00 08 00 00       	mov    edx,0x800
  6cdd3a:	be 00 00 00 00       	mov    esi,0x0
  6cdd3f:	48 89 c7             	mov    rdi,rax
  6cdd42:	e8 21 d5 d7 ff       	call   44b268
  6cdd47:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdd4b:	c7 80 7c 1f 00 00 00 	mov    DWORD PTR [rax+0x1f7c],0x0
  6cdd52:	00 00 00 
  6cdd55:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdd59:	48 05 70 09 00 00    	add    rax,0x970
  6cdd5f:	ba 00 08 00 00       	mov    edx,0x800
  6cdd64:	be 00 00 00 00       	mov    esi,0x0
  6cdd69:	48 89 c7             	mov    rdi,rax
  6cdd6c:	e8 f7 d4 d7 ff       	call   44b268
  6cdd71:	c9                   	leave
  6cdd72:	c3                   	ret

; complete separate reset [0x6cdd74,0x6cde00)
  6cdd74:	55                   	push   rbp
  6cdd75:	48 89 e5             	mov    rbp,rsp
  6cdd78:	48 83 ec 10          	sub    rsp,0x10
  6cdd7c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6cdd80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdd84:	48 05 70 11 00 00    	add    rax,0x1170
  6cdd8a:	ba 00 02 00 00       	mov    edx,0x200
  6cdd8f:	be 00 00 00 00       	mov    esi,0x0
  6cdd94:	48 89 c7             	mov    rdi,rax
  6cdd97:	e8 cc d4 d7 ff       	call   44b268
  6cdd9c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdda0:	48 05 70 13 00 00    	add    rax,0x1370
  6cdda6:	ba 00 02 00 00       	mov    edx,0x200
  6cddab:	be 00 00 00 00       	mov    esi,0x0
  6cddb0:	48 89 c7             	mov    rdi,rax
  6cddb3:	e8 b0 d4 d7 ff       	call   44b268
  6cddb8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cddbc:	48 05 70 15 00 00    	add    rax,0x1570
  6cddc2:	ba 00 02 00 00       	mov    edx,0x200
  6cddc7:	be 00 00 00 00       	mov    esi,0x0
  6cddcc:	48 89 c7             	mov    rdi,rax
  6cddcf:	e8 94 d4 d7 ff       	call   44b268
  6cddd4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cddd8:	48 05 70 17 00 00    	add    rax,0x1770
  6cddde:	ba 00 08 00 00       	mov    edx,0x800
  6cdde3:	be 00 00 00 00       	mov    esi,0x0
  6cdde8:	48 89 c7             	mov    rdi,rax
  6cddeb:	e8 78 d4 d7 ff       	call   44b268
  6cddf0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cddf4:	c7 80 7c 1f 00 00 00 	mov    DWORD PTR [rax+0x1f7c],0x0
  6cddfb:	00 00 00 
  6cddfe:	c9                   	leave
  6cddff:	c3                   	ret

; activation getter [0x69b9ec,0x69ba00)
  69b9ec:	55                   	push   rbp
  69b9ed:	48 89 e5             	mov    rbp,rsp
  69b9f0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  69b9f4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  69b9f8:	8b 80 80 1f 00 00    	mov    eax,DWORD PTR [rax+0x1f80]
  69b9fe:	c9                   	leave
  69b9ff:	c3                   	ret

; allocated array constructor call and stride [0x6da946,0x6da964)
  6da946:	4c 89 ff             	mov    rdi,r15
  6da949:	e8 ae 32 ff ff       	call   6cdbfc
  6da94e:	49 81 c7 88 1f 00 00 	add    r15,0x1f88
  6da955:	49 83 ee 01          	sub    r14,0x1
  6da959:	49 83 fe ff          	cmp    r14,0xffffffffffffffff
  6da95d:	0f 95 c0             	setne  al
  6da960:	84 c0                	test   al,al
  6da962:	75 e2                	jne    6da946

; coordinate assignment and separate reset call [0x6daa5f,0x6daaa0)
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

; later array index assignment [0x6daaa0,0x6daabf)
  6daaa0:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daaa7:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6daaab:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6daaae:	48 98                	cdqe
  6daab0:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6daab7:	48 01 c2             	add    rdx,rax
  6daaba:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6daabd:	89 02                	mov    DWORD PTR [rdx],eax

; activation gates world region update [0x6d97af,0x6d9802)
  6d97af:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d97b3:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d97b7:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6d97ba:	48 98                	cdqe
  6d97bc:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d97c3:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d97c7:	48 89 c7             	mov    rdi,rax
  6d97ca:	e8 1d 22 fc ff       	call   69b9ec
  6d97cf:	85 c0                	test   eax,eax
  6d97d1:	0f 95 c0             	setne  al
  6d97d4:	84 c0                	test   al,al
  6d97d6:	74 3f                	je     6d9817
  6d97d8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d97dc:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6d97df:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6d97e3:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  6d97e7:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  6d97ea:	48 63 d2             	movsxd rdx,edx
  6d97ed:	48 69 d2 88 1f 00 00 	imul   rdx,rdx,0x1f88
  6d97f4:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d97f8:	89 c6                	mov    esi,eax
  6d97fa:	48 89 d7             	mov    rdi,rdx
  6d97fd:	e8 a2 4e ff ff       	call   6ce6a4

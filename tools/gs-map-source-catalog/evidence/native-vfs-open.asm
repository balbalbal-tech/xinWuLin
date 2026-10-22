
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f55a87 <_ZN17KStateChessConfigD1Ev@@Base+0x1bc1>:
  f55a87:	55                   	push   rbp
  f55a88:	48 89 e5             	mov    rbp,rsp
  f55a8b:	41 54                	push   r12
  f55a8d:	53                   	push   rbx
  f55a8e:	48 83 ec 60          	sub    rsp,0x60
  f55a92:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  f55a96:	89 75 94             	mov    DWORD PTR [rbp-0x6c],esi
  f55a99:	89 55 90             	mov    DWORD PTR [rbp-0x70],edx
  f55a9c:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  f55aa1:	74 0b                	je     f55aae <_ZN17KStateChessConfigD1Ev@@Base+0x1be8>
  f55aa3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  f55aa7:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f55aaa:	84 c0                	test   al,al
  f55aac:	75 0a                	jne    f55ab8 <_ZN17KStateChessConfigD1Ev@@Base+0x1bf2>
  f55aae:	b8 00 00 00 00       	mov    eax,0x0
  f55ab3:	e9 88 01 00 00       	jmp    f55c40 <_ZN17KStateChessConfigD1Ev@@Base+0x1d7a>
  f55ab8:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  f55abf:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  f55ac6:	83 7d 94 00          	cmp    DWORD PTR [rbp-0x6c],0x0
  f55aca:	75 06                	jne    f55ad2 <_ZN17KStateChessConfigD1Ev@@Base+0x1c0c>
  f55acc:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  f55ad0:	74 09                	je     f55adb <_ZN17KStateChessConfigD1Ev@@Base+0x1c15>
  f55ad2:	c7 45 d0 01 00 00 00 	mov    DWORD PTR [rbp-0x30],0x1
  f55ad9:	eb 28                	jmp    f55b03 <_ZN17KStateChessConfigD1Ev@@Base+0x1c3d>
  f55adb:	8b 05 ff 6e f4 00    	mov    eax,DWORD PTR [rip+0xf46eff]        # 1e9c9e0 <g_BitMaskTable@@Base+0x80>
  f55ae1:	85 c0                	test   eax,eax
  f55ae3:	74 10                	je     f55af5 <_ZN17KStateChessConfigD1Ev@@Base+0x1c2f>
  f55ae5:	c7 45 d0 02 00 00 00 	mov    DWORD PTR [rbp-0x30],0x2
  f55aec:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  f55af3:	eb 0e                	jmp    f55b03 <_ZN17KStateChessConfigD1Ev@@Base+0x1c3d>
  f55af5:	c7 45 d0 01 00 00 00 	mov    DWORD PTR [rbp-0x30],0x1
  f55afc:	c7 45 d4 02 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x2
  f55b03:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  f55b0a:	00 
  f55b0b:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f55b12:	e9 16 01 00 00       	jmp    f55c2d <_ZN17KStateChessConfigD1Ev@@Base+0x1d67>
  f55b17:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f55b1a:	48 98                	cdqe
  f55b1c:	8b 44 85 d0          	mov    eax,DWORD PTR [rbp+rax*4-0x30]
  f55b20:	83 f8 02             	cmp    eax,0x2
  f55b23:	75 7e                	jne    f55ba3 <_ZN17KStateChessConfigD1Ev@@Base+0x1cdd>
  f55b25:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f55b29:	48 89 c7             	mov    rdi,rax
  f55b2c:	e8 1b 3b 00 00       	call   f5964c <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  f55b31:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  f55b35:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f55b39:	48 89 d6             	mov    rsi,rdx
  f55b3c:	48 89 c7             	mov    rdi,rax
  f55b3f:	e8 2e 3c 00 00       	call   f59772 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x246>
  f55b44:	85 c0                	test   eax,eax
  f55b46:	0f 95 c0             	setne  al
  f55b49:	84 c0                	test   al,al
  f55b4b:	74 17                	je     f55b64 <_ZN17KStateChessConfigD1Ev@@Base+0x1c9e>
  f55b4d:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f55b51:	48 89 c7             	mov    rdi,rax
  f55b54:	e8 83 40 00 00       	call   f59bdc <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x6b0>
  f55b59:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f55b5d:	bb 00 00 00 00       	mov    ebx,0x0
  f55b62:	eb 26                	jmp    f55b8a <_ZN17KStateChessConfigD1Ev@@Base+0x1cc4>
  f55b64:	bb 01 00 00 00       	mov    ebx,0x1
  f55b69:	eb 1f                	jmp    f55b8a <_ZN17KStateChessConfigD1Ev@@Base+0x1cc4>
  f55b6b:	89 d3                	mov    ebx,edx
  f55b6d:	49 89 c4             	mov    r12,rax
  f55b70:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f55b74:	48 89 c7             	mov    rdi,rax
  f55b77:	e8 48 3b 00 00       	call   f596c4 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x198>
  f55b7c:	4c 89 e0             	mov    rax,r12
  f55b7f:	48 63 d3             	movsxd rdx,ebx
  f55b82:	48 89 c7             	mov    rdi,rax
  f55b85:	e8 9e 5c 4f ff       	call   44b828 <_Unwind_Resume@plt>
  f55b8a:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f55b8e:	48 89 c7             	mov    rdi,rax
  f55b91:	e8 2e 3b 00 00       	call   f596c4 <_ZN11KRecycleBinI8KIniFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x198>
  f55b96:	85 db                	test   ebx,ebx
  f55b98:	0f 84 9e 00 00 00    	je     f55c3c <_ZN17KStateChessConfigD1Ev@@Base+0x1d76>
  f55b9e:	e9 86 00 00 00       	jmp    f55c29 <_ZN17KStateChessConfigD1Ev@@Base+0x1d63>
  f55ba3:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f55ba6:	48 98                	cdqe
  f55ba8:	8b 44 85 d0          	mov    eax,DWORD PTR [rbp+rax*4-0x30]
  f55bac:	83 f8 01             	cmp    eax,0x1
  f55baf:	75 78                	jne    f55c29 <_ZN17KStateChessConfigD1Ev@@Base+0x1d63>
  f55bb1:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f55bb5:	48 89 c7             	mov    rdi,rax
  f55bb8:	e8 23 b3 02 00       	call   f80ee0 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x18e6>
  f55bbd:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  f55bc0:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  f55bc4:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f55bc8:	48 89 ce             	mov    rsi,rcx
  f55bcb:	48 89 c7             	mov    rdi,rax
  f55bce:	e8 fb b3 02 00       	call   f80fce <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x19d4>
  f55bd3:	85 c0                	test   eax,eax
  f55bd5:	0f 95 c0             	setne  al
  f55bd8:	84 c0                	test   al,al
  f55bda:	74 17                	je     f55bf3 <_ZN17KStateChessConfigD1Ev@@Base+0x1d2d>
  f55bdc:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f55be0:	48 89 c7             	mov    rdi,rax
  f55be3:	e8 f6 b9 02 00       	call   f815de <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1fe4>
  f55be8:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f55bec:	bb 00 00 00 00       	mov    ebx,0x0
  f55bf1:	eb 26                	jmp    f55c19 <_ZN17KStateChessConfigD1Ev@@Base+0x1d53>
  f55bf3:	bb 01 00 00 00       	mov    ebx,0x1
  f55bf8:	eb 1f                	jmp    f55c19 <_ZN17KStateChessConfigD1Ev@@Base+0x1d53>
  f55bfa:	89 d3                	mov    ebx,edx
  f55bfc:	49 89 c4             	mov    r12,rax
  f55bff:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f55c03:	48 89 c7             	mov    rdi,rax
  f55c06:	e8 25 b3 02 00       	call   f80f30 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1936>
  f55c0b:	4c 89 e0             	mov    rax,r12
  f55c0e:	48 63 d3             	movsxd rdx,ebx
  f55c11:	48 89 c7             	mov    rdi,rax
  f55c14:	e8 0f 5c 4f ff       	call   44b828 <_Unwind_Resume@plt>
  f55c19:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f55c1d:	48 89 c7             	mov    rdi,rax
  f55c20:	e8 0b b3 02 00       	call   f80f30 <_ZN8CryptoPP11CannotFlushD1Ev@@Base+0x1936>
  f55c25:	85 db                	test   ebx,ebx
  f55c27:	74 13                	je     f55c3c <_ZN17KStateChessConfigD1Ev@@Base+0x1d76>
  f55c29:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  f55c2d:	83 7d ec 01          	cmp    DWORD PTR [rbp-0x14],0x1
  f55c31:	0f 9e c0             	setle  al
  f55c34:	84 c0                	test   al,al
  f55c36:	0f 85 db fe ff ff    	jne    f55b17 <_ZN17KStateChessConfigD1Ev@@Base+0x1c51>
  f55c3c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f55c40:	48 83 c4 60          	add    rsp,0x60
  f55c44:	5b                   	pop    rbx
  f55c45:	41 5c                	pop    r12
  f55c47:	c9                   	leave
  f55c48:	c3                   	ret

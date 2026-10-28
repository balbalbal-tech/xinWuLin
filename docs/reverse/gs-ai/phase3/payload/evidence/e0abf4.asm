
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0abf4:
  e0abf4:	55                   	push   rbp
  e0abf5:	48 89 e5             	mov    rbp,rsp
  e0abf8:	53                   	push   rbx
  e0abf9:	48 83 ec 48          	sub    rsp,0x48
  e0abfd:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e0ac01:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  e0ac05:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  e0ac09:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  e0ac10:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0ac14:	8b 80 ec 00 00 00    	mov    eax,DWORD PTR [rax+0xec]
  e0ac1a:	85 c0                	test   eax,eax
  e0ac1c:	0f 84 01 03 00 00    	je     e0af23
  e0ac22:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0ac26:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  e0ac2c:	85 c0                	test   eax,eax
  e0ac2e:	0f 8e ef 02 00 00    	jle    e0af23
  e0ac34:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0ac38:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  e0ac3e:	48 8b 05 83 38 08 01 	mov    rax,QWORD PTR [rip+0x1083883]        # 1e8e4c8
  e0ac45:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e0ac4c:	89 d6                	mov    esi,edx
  e0ac4e:	48 89 c7             	mov    rdi,rax
  e0ac51:	e8 d8 07 6b ff       	call   4bb42e
  e0ac56:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  e0ac5a:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  e0ac5f:	74 21                	je     e0ac82
  e0ac61:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0ac65:	48 89 c7             	mov    rdi,rax
  e0ac68:	e8 5d f2 6a ff       	call   4b9eca
  e0ac6d:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  e0ac71:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  e0ac77:	39 d0                	cmp    eax,edx
  e0ac79:	75 07                	jne    e0ac82
  e0ac7b:	b8 01 00 00 00       	mov    eax,0x1
  e0ac80:	eb 05                	jmp    e0ac87
  e0ac82:	b8 00 00 00 00       	mov    eax,0x0
  e0ac87:	84 c0                	test   al,al
  e0ac89:	0f 84 94 02 00 00    	je     e0af23
  e0ac8f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0ac93:	8b 88 ec 00 00 00    	mov    ecx,DWORD PTR [rax+0xec]
  e0ac99:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0ac9d:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  e0aca0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0aca4:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  e0aca7:	89 c6                	mov    esi,eax
  e0aca9:	48 8b 05 38 1d 08 01 	mov    rax,QWORD PTR [rip+0x1081d38]        # 1e8c9e8
  e0acb0:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0acb7:	e8 4e 67 83 ff       	call   64140a
  e0acbc:	85 c0                	test   eax,eax
  e0acbe:	0f 95 c0             	setne  al
  e0acc1:	84 c0                	test   al,al
  e0acc3:	0f 84 11 02 00 00    	je     e0aeda
  e0acc9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0accd:	8b 80 fc 0e 00 00    	mov    eax,DWORD PTR [rax+0xefc]
  e0acd3:	85 c0                	test   eax,eax
  e0acd5:	0f 84 8c 00 00 00    	je     e0ad67
  e0acdb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0acdf:	8b 80 00 0f 00 00    	mov    eax,DWORD PTR [rax+0xf00]
  e0ace5:	85 c0                	test   eax,eax
  e0ace7:	7e 7e                	jle    e0ad67
  e0ace9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0aced:	8b 98 00 0f 00 00    	mov    ebx,DWORD PTR [rax+0xf00]
  e0acf3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0acf7:	48 89 c7             	mov    rdi,rax
  e0acfa:	e8 bd 9b 6c ff       	call   4d48bc
  e0acff:	b9 00 00 00 00       	mov    ecx,0x0
  e0ad04:	89 da                	mov    edx,ebx
  e0ad06:	89 c6                	mov    esi,eax
  e0ad08:	48 8b 05 b9 37 08 01 	mov    rax,QWORD PTR [rip+0x10837b9]        # 1e8e4c8
  e0ad0f:	48 8d 78 28          	lea    rdi,[rax+0x28]
  e0ad13:	e8 f2 e1 6b ff       	call   4c8f0a
  e0ad18:	83 f8 08             	cmp    eax,0x8
  e0ad1b:	0f 94 c0             	sete   al
  e0ad1e:	84 c0                	test   al,al
  e0ad20:	0f 84 34 01 00 00    	je     e0ae5a
  e0ad26:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0ad2a:	8b 90 fc 0e 00 00    	mov    edx,DWORD PTR [rax+0xefc]
  e0ad30:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0ad34:	89 90 fc 0e 00 00    	mov    DWORD PTR [rax+0xefc],edx
  e0ad3a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0ad3e:	8b 90 00 0f 00 00    	mov    edx,DWORD PTR [rax+0xf00]
  e0ad44:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0ad48:	89 90 00 0f 00 00    	mov    DWORD PTR [rax+0xf00],edx
  e0ad4e:	48 8b 05 73 37 08 01 	mov    rax,QWORD PTR [rip+0x1083773]        # 1e8e4c8
  e0ad55:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e0ad58:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0ad5c:	89 90 20 0f 00 00    	mov    DWORD PTR [rax+0xf20],edx
  e0ad62:	e9 bc 01 00 00       	jmp    e0af23
  e0ad67:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0ad6b:	8b 80 40 12 00 00    	mov    eax,DWORD PTR [rax+0x1240]
  e0ad71:	85 c0                	test   eax,eax
  e0ad73:	0f 8e e2 00 00 00    	jle    e0ae5b
  e0ad79:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0ad7d:	8b 90 40 12 00 00    	mov    edx,DWORD PTR [rax+0x1240]
  e0ad83:	48 8b 05 3e 37 08 01 	mov    rax,QWORD PTR [rip+0x108373e]        # 1e8e4c8
  e0ad8a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e0ad91:	89 d6                	mov    esi,edx
  e0ad93:	48 89 c7             	mov    rdi,rax
  e0ad96:	e8 93 06 6b ff       	call   4bb42e
  e0ad9b:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e0ad9f:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  e0ada4:	74 66                	je     e0ae0c
  e0ada6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e0adaa:	be 05 00 00 00       	mov    esi,0x5
  e0adaf:	48 89 c7             	mov    rdi,rax
  e0adb2:	e8 4f 9b 6c ff       	call   4d4906
  e0adb7:	85 c0                	test   eax,eax
  e0adb9:	75 51                	jne    e0ae0c
  e0adbb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e0adbf:	be 06 00 00 00       	mov    esi,0x6
  e0adc4:	48 89 c7             	mov    rdi,rax
  e0adc7:	e8 3a 9b 6c ff       	call   4d4906
  e0adcc:	85 c0                	test   eax,eax
  e0adce:	75 3c                	jne    e0ae0c
  e0add0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e0add4:	48 89 c7             	mov    rdi,rax
  e0add7:	e8 ee f0 6a ff       	call   4b9eca
  e0addc:	89 c1                	mov    ecx,eax
  e0adde:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0ade2:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  e0ade5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0ade9:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  e0adec:	89 c6                	mov    esi,eax
  e0adee:	48 8b 05 f3 1b 08 01 	mov    rax,QWORD PTR [rip+0x1081bf3]        # 1e8c9e8
  e0adf5:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0adfc:	e8 09 66 83 ff       	call   64140a
  e0ae01:	85 c0                	test   eax,eax
  e0ae03:	74 07                	je     e0ae0c
  e0ae05:	b8 01 00 00 00       	mov    eax,0x1
  e0ae0a:	eb 05                	jmp    e0ae11
  e0ae0c:	b8 00 00 00 00       	mov    eax,0x0
  e0ae11:	84 c0                	test   al,al
  e0ae13:	74 46                	je     e0ae5b
  e0ae15:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e0ae19:	48 89 c7             	mov    rdi,rax
  e0ae1c:	e8 a9 f0 6a ff       	call   4b9eca
  e0ae21:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  e0ae25:	89 82 fc 0e 00 00    	mov    DWORD PTR [rdx+0xefc],eax
  e0ae2b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e0ae2f:	48 89 c7             	mov    rdi,rax
  e0ae32:	e8 85 9a 6c ff       	call   4d48bc
  e0ae37:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  e0ae3b:	89 82 00 0f 00 00    	mov    DWORD PTR [rdx+0xf00],eax
  e0ae41:	48 8b 05 80 36 08 01 	mov    rax,QWORD PTR [rip+0x1083680]        # 1e8e4c8
  e0ae48:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e0ae4b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0ae4f:	89 90 20 0f 00 00    	mov    DWORD PTR [rax+0xf20],edx
  e0ae55:	e9 c9 00 00 00       	jmp    e0af23
  e0ae5a:	90                   	nop
  e0ae5b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0ae5f:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e0ae66:	48 85 c0             	test   rax,rax
  e0ae69:	0f 84 b4 00 00 00    	je     e0af23
  e0ae6f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0ae73:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e0ae7a:	83 e0 01             	and    eax,0x1
  e0ae7d:	84 c0                	test   al,al
  e0ae7f:	74 2a                	je     e0aeab
  e0ae81:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0ae85:	48 8b 80 c8 00 00 00 	mov    rax,QWORD PTR [rax+0xc8]
  e0ae8c:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  e0ae90:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e0ae93:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0ae97:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e0ae9e:	48 83 e8 01          	sub    rax,0x1
  e0aea2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e0aea6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0aea9:	eb 0b                	jmp    e0aeb6
  e0aeab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0aeaf:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e0aeb6:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e0aeba:	48 8b 92 c8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xc8]
  e0aec1:	48 89 d1             	mov    rcx,rdx
  e0aec4:	48 03 4d c8          	add    rcx,QWORD PTR [rbp-0x38]
  e0aec8:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  e0aecc:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  e0aed0:	48 89 de             	mov    rsi,rbx
  e0aed3:	48 89 cf             	mov    rdi,rcx
  e0aed6:	ff d0                	call   rax
  e0aed8:	eb 49                	jmp    e0af23
  e0aeda:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0aede:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  e0aee2:	48 8d 4d d8          	lea    rcx,[rbp-0x28]
  e0aee6:	48 89 ce             	mov    rsi,rcx
  e0aee9:	48 89 c7             	mov    rdi,rax
  e0aeec:	e8 99 4d 7f ff       	call   5ffc8a
  e0aef1:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  e0aef4:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  e0aef7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0aefb:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  e0aefe:	89 c2                	mov    edx,eax
  e0af00:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0af04:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0af0a:	41 89 d8             	mov    r8d,ebx
  e0af0d:	48 89 c6             	mov    rsi,rax
  e0af10:	48 8b 05 d1 1a 08 01 	mov    rax,QWORD PTR [rip+0x1081ad1]        # 1e8c9e8
  e0af17:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0af1e:	e8 b7 57 83 ff       	call   6406da
  e0af23:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e0af26:	48 83 c4 48          	add    rsp,0x48
  e0af2a:	5b                   	pop    rbx
  e0af2b:	c9                   	leave
  e0af2c:	c3                   	ret

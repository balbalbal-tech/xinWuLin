
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006a2804:
  6a2804:	55                   	push   rbp
  6a2805:	48 89 e5             	mov    rbp,rsp
  6a2808:	41 54                	push   r12
  6a280a:	53                   	push   rbx
  6a280b:	48 83 c4 80          	add    rsp,0xffffffffffffff80
  6a280f:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  6a2813:	89 75 94             	mov    DWORD PTR [rbp-0x6c],esi
  6a2816:	89 55 90             	mov    DWORD PTR [rbp-0x70],edx
  6a2819:	89 4d 8c             	mov    DWORD PTR [rbp-0x74],ecx
  6a281c:	44 89 45 88          	mov    DWORD PTR [rbp-0x78],r8d
  6a2820:	44 89 4d 84          	mov    DWORD PTR [rbp-0x7c],r9d
  6a2824:	83 7d 8c ff          	cmp    DWORD PTR [rbp-0x74],0xffffffff
  6a2828:	74 1c                	je     6a2846
  6a282a:	83 7d 8c fe          	cmp    DWORD PTR [rbp-0x74],0xfffffffe
  6a282e:	74 16                	je     6a2846
  6a2830:	83 7d 8c 00          	cmp    DWORD PTR [rbp-0x74],0x0
  6a2834:	78 06                	js     6a283c
  6a2836:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  6a283a:	79 0a                	jns    6a2846
  6a283c:	b8 00 00 00 00       	mov    eax,0x0
  6a2841:	e9 10 0a 00 00       	jmp    6a3256
  6a2846:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  6a284d:	00 
  6a284e:	48 c7 45 b8 00 00 00 	mov    QWORD PTR [rbp-0x48],0x0
  6a2855:	00 
  6a2856:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  6a285d:	00 
  6a285e:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  6a2861:	83 f8 01             	cmp    eax,0x1
  6a2864:	0f 84 0e 02 00 00    	je     6a2a78
  6a286a:	83 f8 02             	cmp    eax,0x2
  6a286d:	0f 84 0f 02 00 00    	je     6a2a82
  6a2873:	85 c0                	test   eax,eax
  6a2875:	0f 85 98 04 00 00    	jne    6a2d13
  6a287b:	48 8b 05 46 bc 7e 01 	mov    rax,QWORD PTR [rip+0x17ebc46]        # 1e8e4c8
  6a2882:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a2889:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  6a288c:	89 d6                	mov    esi,edx
  6a288e:	48 89 c7             	mov    rdi,rax
  6a2891:	e8 98 8b e1 ff       	call   4bb42e
  6a2896:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  6a289a:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  6a289f:	74 17                	je     6a28b8
  6a28a1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a28a5:	48 89 c7             	mov    rdi,rax
  6a28a8:	e8 1d 76 e1 ff       	call   4b9eca
  6a28ad:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a28b1:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6a28b4:	85 c0                	test   eax,eax
  6a28b6:	79 07                	jns    6a28bf
  6a28b8:	b8 01 00 00 00       	mov    eax,0x1
  6a28bd:	eb 05                	jmp    6a28c4
  6a28bf:	b8 00 00 00 00       	mov    eax,0x0
  6a28c4:	84 c0                	test   al,al
  6a28c6:	74 0a                	je     6a28d2
  6a28c8:	b8 00 00 00 00       	mov    eax,0x0
  6a28cd:	e9 84 09 00 00       	jmp    6a3256
  6a28d2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a28d6:	48 89 c7             	mov    rdi,rax
  6a28d9:	e8 10 76 e1 ff       	call   4b9eee
  6a28de:	85 c0                	test   eax,eax
  6a28e0:	0f 95 c0             	setne  al
  6a28e3:	84 c0                	test   al,al
  6a28e5:	74 2a                	je     6a2911
  6a28e7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a28eb:	48 89 c7             	mov    rdi,rax
  6a28ee:	e8 15 76 e1 ff       	call   4b9f08
  6a28f3:	89 c2                	mov    edx,eax
  6a28f5:	48 8b 05 cc bb 7e 01 	mov    rax,QWORD PTR [rip+0x17ebbcc]        # 1e8e4c8
  6a28fc:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6a2903:	89 d6                	mov    esi,edx
  6a2905:	48 89 c7             	mov    rdi,rax
  6a2908:	e8 2f 26 e3 ff       	call   4d4f3c
  6a290d:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  6a2911:	83 7d 8c ff          	cmp    DWORD PTR [rbp-0x74],0xffffffff
  6a2915:	0f 85 d1 00 00 00    	jne    6a29ec
  6a291b:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  6a291f:	79 0a                	jns    6a292b
  6a2921:	b8 00 00 00 00       	mov    eax,0x0
  6a2926:	e9 2b 09 00 00       	jmp    6a3256
  6a292b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a292f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6a2932:	83 f8 03             	cmp    eax,0x3
  6a2935:	74 0c                	je     6a2943
  6a2937:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a293b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6a293e:	83 f8 19             	cmp    eax,0x19
  6a2941:	75 08                	jne    6a294b
  6a2943:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  6a2946:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  6a2949:	eb 29                	jmp    6a2974
  6a294b:	8b 4d 88             	mov    ecx,DWORD PTR [rbp-0x78]
  6a294e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a2952:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  6a2955:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a2959:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6a295c:	89 c6                	mov    esi,eax
  6a295e:	48 8b 05 83 a0 7e 01 	mov    rax,QWORD PTR [rip+0x17ea083]        # 1e8c9e8
  6a2965:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  6a296c:	e8 99 ea f9 ff       	call   64140a
  6a2971:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  6a2974:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  6a2978:	7e 0f                	jle    6a2989
  6a297a:	48 8b 05 cf 88 7e 01 	mov    rax,QWORD PTR [rip+0x17e88cf]        # 1e8b250
  6a2981:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a2984:	3b 45 88             	cmp    eax,DWORD PTR [rbp-0x78]
  6a2987:	7f 0a                	jg     6a2993
  6a2989:	b8 00 00 00 00       	mov    eax,0x0
  6a298e:	e9 c3 08 00 00       	jmp    6a3256
  6a2993:	48 8b 05 2e bb 7e 01 	mov    rax,QWORD PTR [rip+0x17ebb2e]        # 1e8e4c8
  6a299a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a29a1:	8b 55 88             	mov    edx,DWORD PTR [rbp-0x78]
  6a29a4:	89 d6                	mov    esi,edx
  6a29a6:	48 89 c7             	mov    rdi,rax
  6a29a9:	e8 80 8a e1 ff       	call   4bb42e
  6a29ae:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6a29b2:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  6a29b7:	75 0a                	jne    6a29c3
  6a29b9:	b8 00 00 00 00       	mov    eax,0x0
  6a29be:	e9 93 08 00 00       	jmp    6a3256
  6a29c3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a29c7:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  6a29ca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6a29ce:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6a29d1:	39 c2                	cmp    edx,eax
  6a29d3:	74 0a                	je     6a29df
  6a29d5:	b8 00 00 00 00       	mov    eax,0x0
  6a29da:	e9 77 08 00 00       	jmp    6a3256
  6a29df:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6a29e3:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  6a29e7:	e9 3e 03 00 00       	jmp    6a2d2a
  6a29ec:	83 7d 8c fe          	cmp    DWORD PTR [rbp-0x74],0xfffffffe
  6a29f0:	0f 85 27 03 00 00    	jne    6a2d1d
  6a29f6:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  6a29fa:	7f 0a                	jg     6a2a06
  6a29fc:	b8 00 00 00 00       	mov    eax,0x0
  6a2a01:	e9 50 08 00 00       	jmp    6a3256
  6a2a06:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  6a2a09:	89 c6                	mov    esi,eax
  6a2a0b:	48 8b 05 ee b5 7e 01 	mov    rax,QWORD PTR [rip+0x17eb5ee]        # 1e8e000
  6a2a12:	48 89 c7             	mov    rdi,rax
  6a2a15:	e8 8e 4e f3 ff       	call   5d78a8
  6a2a1a:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  6a2a1d:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  6a2a21:	7f 0a                	jg     6a2a2d
  6a2a23:	b8 00 00 00 00       	mov    eax,0x0
  6a2a28:	e9 29 08 00 00       	jmp    6a3256
  6a2a2d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a2a31:	8b 58 74             	mov    ebx,DWORD PTR [rax+0x74]
  6a2a34:	48 8b 05 c5 b5 7e 01 	mov    rax,QWORD PTR [rip+0x17eb5c5]        # 1e8e000
  6a2a3b:	48 89 c7             	mov    rdi,rax
  6a2a3e:	e8 8f 4e f3 ff       	call   5d78d2
  6a2a43:	48 89 c1             	mov    rcx,rax
  6a2a46:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  6a2a49:	48 63 d0             	movsxd rdx,eax
  6a2a4c:	48 89 d0             	mov    rax,rdx
  6a2a4f:	48 c1 e0 03          	shl    rax,0x3
  6a2a53:	48 01 d0             	add    rax,rdx
  6a2a56:	48 c1 e0 05          	shl    rax,0x5
  6a2a5a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a2a5e:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  6a2a61:	39 c3                	cmp    ebx,eax
  6a2a63:	0f 95 c0             	setne  al
  6a2a66:	84 c0                	test   al,al
  6a2a68:	0f 84 b2 02 00 00    	je     6a2d20
  6a2a6e:	b8 00 00 00 00       	mov    eax,0x0
  6a2a73:	e9 de 07 00 00       	jmp    6a3256
  6a2a78:	b8 00 00 00 00       	mov    eax,0x0
  6a2a7d:	e9 d4 07 00 00       	jmp    6a3256
  6a2a82:	83 7d 94 00          	cmp    DWORD PTR [rbp-0x6c],0x0
  6a2a86:	7e 71                	jle    6a2af9
  6a2a88:	48 8b 05 c1 87 7e 01 	mov    rax,QWORD PTR [rip+0x17e87c1]        # 1e8b250
  6a2a8f:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  6a2a92:	3b 45 94             	cmp    eax,DWORD PTR [rbp-0x6c]
  6a2a95:	7e 62                	jle    6a2af9
  6a2a97:	48 8b 05 62 b5 7e 01 	mov    rax,QWORD PTR [rip+0x17eb562]        # 1e8e000
  6a2a9e:	48 89 c7             	mov    rdi,rax
  6a2aa1:	e8 2c 4e f3 ff       	call   5d78d2
  6a2aa6:	48 89 c1             	mov    rcx,rax
  6a2aa9:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  6a2aac:	48 63 d0             	movsxd rdx,eax
  6a2aaf:	48 89 d0             	mov    rax,rdx
  6a2ab2:	48 c1 e0 03          	shl    rax,0x3
  6a2ab6:	48 01 d0             	add    rax,rdx
  6a2ab9:	48 c1 e0 05          	shl    rax,0x5
  6a2abd:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a2ac1:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6a2ac4:	85 c0                	test   eax,eax
  6a2ac6:	78 31                	js     6a2af9
  6a2ac8:	48 8b 05 31 b5 7e 01 	mov    rax,QWORD PTR [rip+0x17eb531]        # 1e8e000
  6a2acf:	48 89 c7             	mov    rdi,rax
  6a2ad2:	e8 fb 4d f3 ff       	call   5d78d2
  6a2ad7:	48 89 c1             	mov    rcx,rax
  6a2ada:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  6a2add:	48 63 d0             	movsxd rdx,eax
  6a2ae0:	48 89 d0             	mov    rax,rdx
  6a2ae3:	48 c1 e0 03          	shl    rax,0x3
  6a2ae7:	48 01 d0             	add    rax,rdx
  6a2aea:	48 c1 e0 05          	shl    rax,0x5
  6a2aee:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a2af2:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  6a2af5:	85 c0                	test   eax,eax
  6a2af7:	79 07                	jns    6a2b00
  6a2af9:	b8 01 00 00 00       	mov    eax,0x1
  6a2afe:	eb 05                	jmp    6a2b05
  6a2b00:	b8 00 00 00 00       	mov    eax,0x0
  6a2b05:	84 c0                	test   al,al
  6a2b07:	74 0a                	je     6a2b13
  6a2b09:	b8 00 00 00 00       	mov    eax,0x0
  6a2b0e:	e9 43 07 00 00       	jmp    6a3256
  6a2b13:	83 7d 8c ff          	cmp    DWORD PTR [rbp-0x74],0xffffffff
  6a2b17:	0f 85 48 01 00 00    	jne    6a2c65
  6a2b1d:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  6a2b21:	79 0a                	jns    6a2b2d
  6a2b23:	b8 00 00 00 00       	mov    eax,0x0
  6a2b28:	e9 29 07 00 00       	jmp    6a3256
  6a2b2d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2b31:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6a2b34:	83 f8 03             	cmp    eax,0x3
  6a2b37:	74 0c                	je     6a2b45
  6a2b39:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2b3d:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6a2b40:	83 f8 19             	cmp    eax,0x19
  6a2b43:	75 08                	jne    6a2b4d
  6a2b45:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  6a2b48:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  6a2b4b:	eb 7e                	jmp    6a2bcb
  6a2b4d:	44 8b 65 88          	mov    r12d,DWORD PTR [rbp-0x78]
  6a2b51:	48 8b 05 a8 b4 7e 01 	mov    rax,QWORD PTR [rip+0x17eb4a8]        # 1e8e000
  6a2b58:	48 89 c7             	mov    rdi,rax
  6a2b5b:	e8 72 4d f3 ff       	call   5d78d2
  6a2b60:	48 89 c1             	mov    rcx,rax
  6a2b63:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  6a2b66:	48 63 d0             	movsxd rdx,eax
  6a2b69:	48 89 d0             	mov    rax,rdx
  6a2b6c:	48 c1 e0 03          	shl    rax,0x3
  6a2b70:	48 01 d0             	add    rax,rdx
  6a2b73:	48 c1 e0 05          	shl    rax,0x5
  6a2b77:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a2b7b:	8b 98 90 00 00 00    	mov    ebx,DWORD PTR [rax+0x90]
  6a2b81:	48 8b 05 78 b4 7e 01 	mov    rax,QWORD PTR [rip+0x17eb478]        # 1e8e000
  6a2b88:	48 89 c7             	mov    rdi,rax
  6a2b8b:	e8 42 4d f3 ff       	call   5d78d2
  6a2b90:	48 89 c1             	mov    rcx,rax
  6a2b93:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  6a2b96:	48 63 d0             	movsxd rdx,eax
  6a2b99:	48 89 d0             	mov    rax,rdx
  6a2b9c:	48 c1 e0 03          	shl    rax,0x3
  6a2ba0:	48 01 d0             	add    rax,rdx
  6a2ba3:	48 c1 e0 05          	shl    rax,0x5
  6a2ba7:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a2bab:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  6a2bae:	44 89 e1             	mov    ecx,r12d
  6a2bb1:	89 da                	mov    edx,ebx
  6a2bb3:	89 c6                	mov    esi,eax
  6a2bb5:	48 8b 05 2c 9e 7e 01 	mov    rax,QWORD PTR [rip+0x17e9e2c]        # 1e8c9e8
  6a2bbc:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  6a2bc3:	e8 42 e8 f9 ff       	call   64140a
  6a2bc8:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  6a2bcb:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  6a2bcf:	7e 0f                	jle    6a2be0
  6a2bd1:	48 8b 05 78 86 7e 01 	mov    rax,QWORD PTR [rip+0x17e8678]        # 1e8b250
  6a2bd8:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a2bdb:	3b 45 88             	cmp    eax,DWORD PTR [rbp-0x78]
  6a2bde:	7f 0a                	jg     6a2bea
  6a2be0:	b8 00 00 00 00       	mov    eax,0x0
  6a2be5:	e9 6c 06 00 00       	jmp    6a3256
  6a2bea:	48 8b 05 d7 b8 7e 01 	mov    rax,QWORD PTR [rip+0x17eb8d7]        # 1e8e4c8
  6a2bf1:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a2bf8:	8b 55 88             	mov    edx,DWORD PTR [rbp-0x78]
  6a2bfb:	89 d6                	mov    esi,edx
  6a2bfd:	48 89 c7             	mov    rdi,rax
  6a2c00:	e8 29 88 e1 ff       	call   4bb42e
  6a2c05:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6a2c09:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6a2c0e:	75 0a                	jne    6a2c1a
  6a2c10:	b8 00 00 00 00       	mov    eax,0x0
  6a2c15:	e9 3c 06 00 00       	jmp    6a3256
  6a2c1a:	48 8b 05 df b3 7e 01 	mov    rax,QWORD PTR [rip+0x17eb3df]        # 1e8e000
  6a2c21:	48 89 c7             	mov    rdi,rax
  6a2c24:	e8 a9 4c f3 ff       	call   5d78d2
  6a2c29:	48 89 c1             	mov    rcx,rax
  6a2c2c:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  6a2c2f:	48 63 d0             	movsxd rdx,eax
  6a2c32:	48 89 d0             	mov    rax,rdx
  6a2c35:	48 c1 e0 03          	shl    rax,0x3
  6a2c39:	48 01 d0             	add    rax,rdx
  6a2c3c:	48 c1 e0 05          	shl    rax,0x5
  6a2c40:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a2c44:	8b 50 3c             	mov    edx,DWORD PTR [rax+0x3c]
  6a2c47:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a2c4b:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6a2c4e:	39 c2                	cmp    edx,eax
  6a2c50:	0f 95 c0             	setne  al
  6a2c53:	84 c0                	test   al,al
  6a2c55:	0f 84 c8 00 00 00    	je     6a2d23
  6a2c5b:	b8 00 00 00 00       	mov    eax,0x0
  6a2c60:	e9 f1 05 00 00       	jmp    6a3256
  6a2c65:	83 7d 8c fe          	cmp    DWORD PTR [rbp-0x74],0xfffffffe
  6a2c69:	0f 85 b7 00 00 00    	jne    6a2d26
  6a2c6f:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  6a2c73:	7f 0a                	jg     6a2c7f
  6a2c75:	b8 00 00 00 00       	mov    eax,0x0
  6a2c7a:	e9 d7 05 00 00       	jmp    6a3256
  6a2c7f:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  6a2c82:	89 c6                	mov    esi,eax
  6a2c84:	48 8b 05 75 b3 7e 01 	mov    rax,QWORD PTR [rip+0x17eb375]        # 1e8e000
  6a2c8b:	48 89 c7             	mov    rdi,rax
  6a2c8e:	e8 15 4c f3 ff       	call   5d78a8
  6a2c93:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  6a2c96:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  6a2c9a:	7f 0a                	jg     6a2ca6
  6a2c9c:	b8 00 00 00 00       	mov    eax,0x0
  6a2ca1:	e9 b0 05 00 00       	jmp    6a3256
  6a2ca6:	48 8b 05 53 b3 7e 01 	mov    rax,QWORD PTR [rip+0x17eb353]        # 1e8e000
  6a2cad:	48 89 c7             	mov    rdi,rax
  6a2cb0:	e8 1d 4c f3 ff       	call   5d78d2
  6a2cb5:	48 89 c1             	mov    rcx,rax
  6a2cb8:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  6a2cbb:	48 63 d0             	movsxd rdx,eax
  6a2cbe:	48 89 d0             	mov    rax,rdx
  6a2cc1:	48 c1 e0 03          	shl    rax,0x3
  6a2cc5:	48 01 d0             	add    rax,rdx
  6a2cc8:	48 c1 e0 05          	shl    rax,0x5
  6a2ccc:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a2cd0:	8b 58 3c             	mov    ebx,DWORD PTR [rax+0x3c]
  6a2cd3:	48 8b 05 26 b3 7e 01 	mov    rax,QWORD PTR [rip+0x17eb326]        # 1e8e000
  6a2cda:	48 89 c7             	mov    rdi,rax
  6a2cdd:	e8 f0 4b f3 ff       	call   5d78d2
  6a2ce2:	48 89 c1             	mov    rcx,rax
  6a2ce5:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  6a2ce8:	48 63 d0             	movsxd rdx,eax
  6a2ceb:	48 89 d0             	mov    rax,rdx
  6a2cee:	48 c1 e0 03          	shl    rax,0x3
  6a2cf2:	48 01 d0             	add    rax,rdx
  6a2cf5:	48 c1 e0 05          	shl    rax,0x5
  6a2cf9:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a2cfd:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  6a2d00:	39 c3                	cmp    ebx,eax
  6a2d02:	0f 95 c0             	setne  al
  6a2d05:	84 c0                	test   al,al
  6a2d07:	74 20                	je     6a2d29
  6a2d09:	b8 00 00 00 00       	mov    eax,0x0
  6a2d0e:	e9 43 05 00 00       	jmp    6a3256
  6a2d13:	b8 00 00 00 00       	mov    eax,0x0
  6a2d18:	e9 39 05 00 00       	jmp    6a3256
  6a2d1d:	90                   	nop
  6a2d1e:	eb 0a                	jmp    6a2d2a
  6a2d20:	90                   	nop
  6a2d21:	eb 07                	jmp    6a2d2a
  6a2d23:	90                   	nop
  6a2d24:	eb 04                	jmp    6a2d2a
  6a2d26:	90                   	nop
  6a2d27:	eb 01                	jmp    6a2d2a
  6a2d29:	90                   	nop
  6a2d2a:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  6a2d2f:	75 0e                	jne    6a2d3f
  6a2d31:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a2d35:	48 89 c7             	mov    rdi,rax
  6a2d38:	e8 bf b9 f2 ff       	call   5ce6fc
  6a2d3d:	eb 04                	jmp    6a2d43
  6a2d3f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6a2d43:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6a2d47:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  6a2d4c:	74 5c                	je     6a2daa
  6a2d4e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2d52:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  6a2d55:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a2d59:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  6a2d5d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a2d61:	41 b8 00 00 00 00    	mov    r8d,0x0
  6a2d67:	48 89 de             	mov    rsi,rbx
  6a2d6a:	48 89 c7             	mov    rdi,rax
  6a2d6d:	e8 e4 d6 e3 ff       	call   4e0456
  6a2d72:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2d76:	8b 58 08             	mov    ebx,DWORD PTR [rax+0x8]
  6a2d79:	48 8b 75 b0          	mov    rsi,QWORD PTR [rbp-0x50]
  6a2d7d:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  6a2d81:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a2d84:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a2d88:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  6a2d8f:	ff 
  6a2d90:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  6a2d97:	41 b9 00 00 00 00    	mov    r9d,0x0
  6a2d9d:	49 89 f0             	mov    r8,rsi
  6a2da0:	89 de                	mov    esi,ebx
  6a2da2:	48 89 c7             	mov    rdi,rax
  6a2da5:	e8 08 d6 e3 ff       	call   4e03b2
  6a2daa:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6a2db1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2db5:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6a2db8:	83 f8 32             	cmp    eax,0x32
  6a2dbb:	0f 87 69 03 00 00    	ja     6a312a
  6a2dc1:	89 c0                	mov    eax,eax
  6a2dc3:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  6a2dca:	00 
  6a2dcb:	48 8d 05 a6 12 d1 00 	lea    rax,[rip+0xd112a6]        # 13b4078
  6a2dd2:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  6a2dd5:	48 63 d0             	movsxd rdx,eax
  6a2dd8:	48 8d 05 99 12 d1 00 	lea    rax,[rip+0xd11299]        # 13b4078
  6a2ddf:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6a2de3:	ff e0                	jmp    rax
  6a2de5:	8b 7d 84             	mov    edi,DWORD PTR [rbp-0x7c]
  6a2de8:	8b 75 88             	mov    esi,DWORD PTR [rbp-0x78]
  6a2deb:	8b 4d 8c             	mov    ecx,DWORD PTR [rbp-0x74]
  6a2dee:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a2df1:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a2df4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2df8:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  6a2dff:	41 89 f9             	mov    r9d,edi
  6a2e02:	41 89 f0             	mov    r8d,esi
  6a2e05:	89 de                	mov    esi,ebx
  6a2e07:	48 89 c7             	mov    rdi,rax
  6a2e0a:	e8 05 09 00 00       	call   6a3714
  6a2e0f:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a2e12:	e9 13 03 00 00       	jmp    6a312a
  6a2e17:	8b 7d 84             	mov    edi,DWORD PTR [rbp-0x7c]
  6a2e1a:	8b 75 88             	mov    esi,DWORD PTR [rbp-0x78]
  6a2e1d:	8b 4d 8c             	mov    ecx,DWORD PTR [rbp-0x74]
  6a2e20:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a2e23:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a2e26:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2e2a:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  6a2e31:	41 89 f9             	mov    r9d,edi
  6a2e34:	41 89 f0             	mov    r8d,esi
  6a2e37:	89 de                	mov    esi,ebx
  6a2e39:	48 89 c7             	mov    rdi,rax
  6a2e3c:	e8 d3 08 00 00       	call   6a3714
  6a2e41:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a2e44:	e9 e1 02 00 00       	jmp    6a312a
  6a2e49:	83 7d 8c ff          	cmp    DWORD PTR [rbp-0x74],0xffffffff
  6a2e4d:	75 28                	jne    6a2e77
  6a2e4f:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  6a2e52:	3b 45 94             	cmp    eax,DWORD PTR [rbp-0x6c]
  6a2e55:	74 20                	je     6a2e77
  6a2e57:	8b 4d 88             	mov    ecx,DWORD PTR [rbp-0x78]
  6a2e5a:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a2e5d:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a2e60:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2e64:	89 de                	mov    esi,ebx
  6a2e66:	48 89 c7             	mov    rdi,rax
  6a2e69:	e8 3e 62 00 00       	call   6a90ac
  6a2e6e:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a2e71:	90                   	nop
  6a2e72:	e9 b3 02 00 00       	jmp    6a312a
  6a2e77:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6a2e7e:	e9 a7 02 00 00       	jmp    6a312a
  6a2e83:	83 7d 8c ff          	cmp    DWORD PTR [rbp-0x74],0xffffffff
  6a2e87:	75 1f                	jne    6a2ea8
  6a2e89:	8b 4d 88             	mov    ecx,DWORD PTR [rbp-0x78]
  6a2e8c:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a2e8f:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a2e92:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2e96:	89 de                	mov    esi,ebx
  6a2e98:	48 89 c7             	mov    rdi,rax
  6a2e9b:	e8 4e 4d 00 00       	call   6a7bee
  6a2ea0:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a2ea3:	e9 82 02 00 00       	jmp    6a312a
  6a2ea8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2eac:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6a2eaf:	83 f8 01             	cmp    eax,0x1
  6a2eb2:	75 52                	jne    6a2f06
  6a2eb4:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  6a2eb7:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a2ebb:	48 63 d0             	movsxd rdx,eax
  6a2ebe:	48 89 d0             	mov    rax,rdx
  6a2ec1:	48 c1 e0 02          	shl    rax,0x2
  6a2ec5:	48 01 d0             	add    rax,rdx
  6a2ec8:	48 01 c0             	add    rax,rax
  6a2ecb:	48 01 d0             	add    rax,rdx
  6a2ece:	48 c1 e0 05          	shl    rax,0x5
  6a2ed2:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a2ed6:	48 05 94 00 00 00    	add    rax,0x94
  6a2edc:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a2edf:	83 e0 02             	and    eax,0x2
  6a2ee2:	85 c0                	test   eax,eax
  6a2ee4:	74 20                	je     6a2f06
  6a2ee6:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  6a2ee9:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a2eec:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a2eef:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2ef3:	89 de                	mov    esi,ebx
  6a2ef5:	48 89 c7             	mov    rdi,rax
  6a2ef8:	e8 f1 4c 00 00       	call   6a7bee
  6a2efd:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a2f00:	90                   	nop
  6a2f01:	e9 24 02 00 00       	jmp    6a312a
  6a2f06:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6a2f0d:	e9 18 02 00 00       	jmp    6a312a
  6a2f12:	83 7d 8c ff          	cmp    DWORD PTR [rbp-0x74],0xffffffff
  6a2f16:	75 1f                	jne    6a2f37
  6a2f18:	8b 4d 88             	mov    ecx,DWORD PTR [rbp-0x78]
  6a2f1b:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a2f1e:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a2f21:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2f25:	89 de                	mov    esi,ebx
  6a2f27:	48 89 c7             	mov    rdi,rax
  6a2f2a:	e8 bf 4c 00 00       	call   6a7bee
  6a2f2f:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a2f32:	e9 f3 01 00 00       	jmp    6a312a
  6a2f37:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6a2f3e:	e9 e7 01 00 00       	jmp    6a312a
  6a2f43:	83 7d 8c ff          	cmp    DWORD PTR [rbp-0x74],0xffffffff
  6a2f47:	75 25                	jne    6a2f6e
  6a2f49:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  6a2f4c:	3b 45 94             	cmp    eax,DWORD PTR [rbp-0x6c]
  6a2f4f:	75 1d                	jne    6a2f6e
  6a2f51:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a2f54:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  6a2f57:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2f5b:	89 ce                	mov    esi,ecx
  6a2f5d:	48 89 c7             	mov    rdi,rax
  6a2f60:	e8 f7 4b 00 00       	call   6a7b5c
  6a2f65:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a2f68:	90                   	nop
  6a2f69:	e9 bc 01 00 00       	jmp    6a312a
  6a2f6e:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6a2f75:	e9 b0 01 00 00       	jmp    6a312a
  6a2f7a:	8b 75 88             	mov    esi,DWORD PTR [rbp-0x78]
  6a2f7d:	8b 4d 8c             	mov    ecx,DWORD PTR [rbp-0x74]
  6a2f80:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a2f83:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a2f86:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2f8a:	41 89 f0             	mov    r8d,esi
  6a2f8d:	89 de                	mov    esi,ebx
  6a2f8f:	48 89 c7             	mov    rdi,rax
  6a2f92:	e8 c5 56 00 00       	call   6a865c
  6a2f97:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a2f9a:	e9 8b 01 00 00       	jmp    6a312a
  6a2f9f:	8b 4d 88             	mov    ecx,DWORD PTR [rbp-0x78]
  6a2fa2:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a2fa5:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a2fa8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2fac:	89 de                	mov    esi,ebx
  6a2fae:	48 89 c7             	mov    rdi,rax
  6a2fb1:	e8 d0 58 00 00       	call   6a8886
  6a2fb6:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a2fb9:	e9 6c 01 00 00       	jmp    6a312a
  6a2fbe:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  6a2fc1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2fc5:	89 d6                	mov    esi,edx
  6a2fc7:	48 89 c7             	mov    rdi,rax
  6a2fca:	e8 ab 62 00 00       	call   6a927a
  6a2fcf:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a2fd2:	e9 53 01 00 00       	jmp    6a312a
  6a2fd7:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a2fda:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  6a2fdd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2fe1:	89 ce                	mov    esi,ecx
  6a2fe3:	48 89 c7             	mov    rdi,rax
  6a2fe6:	e8 21 63 00 00       	call   6a930c
  6a2feb:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a2fee:	e9 37 01 00 00       	jmp    6a312a
  6a2ff3:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  6a2ff6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a2ffa:	89 d6                	mov    esi,edx
  6a2ffc:	48 89 c7             	mov    rdi,rax
  6a2fff:	e8 86 69 00 00       	call   6a998a
  6a3004:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a3007:	e9 1e 01 00 00       	jmp    6a312a
  6a300c:	8b 75 88             	mov    esi,DWORD PTR [rbp-0x78]
  6a300f:	8b 4d 8c             	mov    ecx,DWORD PTR [rbp-0x74]
  6a3012:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a3015:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a3018:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a301c:	41 89 f0             	mov    r8d,esi
  6a301f:	89 de                	mov    esi,ebx
  6a3021:	48 89 c7             	mov    rdi,rax
  6a3024:	e8 9d 74 00 00       	call   6aa4c6
  6a3029:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a302c:	e9 f9 00 00 00       	jmp    6a312a
  6a3031:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  6a3034:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a3037:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a303a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a303e:	89 de                	mov    esi,ebx
  6a3040:	48 89 c7             	mov    rdi,rax
  6a3043:	e8 a6 4b 00 00       	call   6a7bee
  6a3048:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a304b:	e9 da 00 00 00       	jmp    6a312a
  6a3050:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a3053:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  6a3056:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a305a:	89 ce                	mov    esi,ecx
  6a305c:	48 89 c7             	mov    rdi,rax
  6a305f:	e8 4a 66 00 00       	call   6a96ae
  6a3064:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a3067:	e9 be 00 00 00       	jmp    6a312a
  6a306c:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  6a306f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a3073:	89 d6                	mov    esi,edx
  6a3075:	48 89 c7             	mov    rdi,rax
  6a3078:	e8 87 75 00 00       	call   6aa604
  6a307d:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a3080:	e9 a5 00 00 00       	jmp    6a312a
  6a3085:	8b 75 88             	mov    esi,DWORD PTR [rbp-0x78]
  6a3088:	8b 4d 8c             	mov    ecx,DWORD PTR [rbp-0x74]
  6a308b:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a308e:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a3091:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a3095:	41 89 f0             	mov    r8d,esi
  6a3098:	89 de                	mov    esi,ebx
  6a309a:	48 89 c7             	mov    rdi,rax
  6a309d:	e8 8c 75 00 00       	call   6aa62e
  6a30a2:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a30a5:	e9 80 00 00 00       	jmp    6a312a
  6a30aa:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a30ad:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  6a30b0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a30b4:	89 ce                	mov    esi,ecx
  6a30b6:	48 89 c7             	mov    rdi,rax
  6a30b9:	e8 f6 4b 00 00       	call   6a7cb4
  6a30be:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a30c1:	eb 67                	jmp    6a312a
  6a30c3:	8b 75 88             	mov    esi,DWORD PTR [rbp-0x78]
  6a30c6:	8b 4d 8c             	mov    ecx,DWORD PTR [rbp-0x74]
  6a30c9:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a30cc:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a30cf:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a30d3:	41 89 f0             	mov    r8d,esi
  6a30d6:	89 de                	mov    esi,ebx
  6a30d8:	48 89 c7             	mov    rdi,rax
  6a30db:	e8 ba 4c 00 00       	call   6a7d9a
  6a30e0:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a30e3:	eb 45                	jmp    6a312a
  6a30e5:	83 7d 8c ff          	cmp    DWORD PTR [rbp-0x74],0xffffffff
  6a30e9:	75 1c                	jne    6a3107
  6a30eb:	8b 4d 88             	mov    ecx,DWORD PTR [rbp-0x78]
  6a30ee:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6a30f1:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a30f4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a30f8:	89 de                	mov    esi,ebx
  6a30fa:	48 89 c7             	mov    rdi,rax
  6a30fd:	e8 a2 51 00 00       	call   6a82a4
  6a3102:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a3105:	eb 23                	jmp    6a312a
  6a3107:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6a310e:	eb 1a                	jmp    6a312a
  6a3110:	8b 4d 88             	mov    ecx,DWORD PTR [rbp-0x78]
  6a3113:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  6a3116:	8b 5d 94             	mov    ebx,DWORD PTR [rbp-0x6c]
  6a3119:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a311d:	89 de                	mov    esi,ebx
  6a311f:	48 89 c7             	mov    rdi,rax
  6a3122:	e8 ef 74 00 00       	call   6aa616
  6a3127:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a312a:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  6a312e:	0f 84 f4 00 00 00    	je     6a3228
  6a3134:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a3138:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  6a313b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a313f:	8b 4d 90             	mov    ecx,DWORD PTR [rbp-0x70]
  6a3142:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a3148:	f3 0f 10 05 a8 d0 d1 	movss  xmm0,DWORD PTR [rip+0xd1d0a8]        # 13c01f8
  6a314f:	00 
  6a3150:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6a3156:	48 89 c6             	mov    rsi,rax
  6a3159:	48 8b 05 c0 a7 7e 01 	mov    rax,QWORD PTR [rip+0x17ea7c0]        # 1e8d920
  6a3160:	48 89 c7             	mov    rdi,rax
  6a3163:	e8 e2 e0 01 00       	call   6c124a
  6a3168:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  6a316d:	74 52                	je     6a31c1
  6a316f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a3173:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6a3176:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6a3179:	83 7d e8 ff          	cmp    DWORD PTR [rbp-0x18],0xffffffff
  6a317d:	74 42                	je     6a31c1
  6a317f:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  6a3183:	74 3c                	je     6a31c1
  6a3185:	83 7d e8 03          	cmp    DWORD PTR [rbp-0x18],0x3
  6a3189:	74 36                	je     6a31c1
  6a318b:	83 7d e8 19          	cmp    DWORD PTR [rbp-0x18],0x19
  6a318f:	74 30                	je     6a31c1
  6a3191:	83 7d e8 06          	cmp    DWORD PTR [rbp-0x18],0x6
  6a3195:	74 2a                	je     6a31c1
  6a3197:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a319b:	48 8d 98 30 0c 00 00 	lea    rbx,[rax+0xc30]
  6a31a2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a31a6:	41 b8 00 00 00 00    	mov    r8d,0x0
  6a31ac:	b9 00 00 00 00       	mov    ecx,0x0
  6a31b1:	48 89 c2             	mov    rdx,rax
  6a31b4:	be 06 00 00 00       	mov    esi,0x6
  6a31b9:	48 89 df             	mov    rdi,rbx
  6a31bc:	e8 a3 4c 47 00       	call   b17e64
  6a31c1:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  6a31c6:	0f 84 87 00 00 00    	je     6a3253
  6a31cc:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a31d0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a31d3:	48 83 c0 10          	add    rax,0x10
  6a31d7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a31da:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  6a31de:	be 06 00 00 00       	mov    esi,0x6
  6a31e3:	48 89 d7             	mov    rdi,rdx
  6a31e6:	ff d0                	call   rax
  6a31e8:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6a31eb:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  6a31ef:	78 62                	js     6a3253
  6a31f1:	83 7d ec 07          	cmp    DWORD PTR [rbp-0x14],0x7
  6a31f5:	7f 5c                	jg     6a3253
  6a31f7:	c6 45 a0 04          	mov    BYTE PTR [rbp-0x60],0x4
  6a31fb:	c7 45 a1 ff ff ff ff 	mov    DWORD PTR [rbp-0x5f],0xffffffff
  6a3202:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6a3206:	48 8d 98 f8 50 00 00 	lea    rbx,[rax+0x50f8]
  6a320d:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6a3211:	b9 04 00 00 00       	mov    ecx,0x4
  6a3216:	ba 44 01 00 00       	mov    edx,0x144
  6a321b:	48 89 c6             	mov    rsi,rax
  6a321e:	48 89 df             	mov    rdi,rbx
  6a3221:	e8 c6 ed 31 00       	call   9c1fec
  6a3226:	eb 2b                	jmp    6a3253
  6a3228:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  6a322d:	74 24                	je     6a3253
  6a322f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a3233:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  6a3236:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a323a:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  6a323e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6a3242:	41 b8 00 00 00 00    	mov    r8d,0x0
  6a3248:	48 89 de             	mov    rsi,rbx
  6a324b:	48 89 c7             	mov    rdi,rax
  6a324e:	e8 03 d2 e3 ff       	call   4e0456
  6a3253:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6a3256:	48 83 ec 80          	sub    rsp,0xffffffffffffff80
  6a325a:	5b                   	pop    rbx
  6a325b:	41 5c                	pop    r12
  6a325d:	c9                   	leave
  6a325e:	c3                   	ret

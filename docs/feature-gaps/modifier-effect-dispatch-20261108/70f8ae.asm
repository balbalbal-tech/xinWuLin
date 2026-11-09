  70f8ae:	55                   	push   rbp
  70f8af:	48 89 e5             	mov    rbp,rsp
  70f8b2:	41 55                	push   r13
  70f8b4:	41 54                	push   r12
  70f8b6:	53                   	push   rbx
  70f8b7:	48 81 ec f8 07 00 00 	sub    rsp,0x7f8
  70f8be:	48 89 bd 58 f8 ff ff 	mov    QWORD PTR [rbp-0x7a8],rdi
  70f8c5:	48 89 b5 50 f8 ff ff 	mov    QWORD PTR [rbp-0x7b0],rsi
  70f8cc:	48 89 95 48 f8 ff ff 	mov    QWORD PTR [rbp-0x7b8],rdx
  70f8d3:	89 8d 44 f8 ff ff    	mov    DWORD PTR [rbp-0x7bc],ecx
  70f8d9:	44 89 85 40 f8 ff ff 	mov    DWORD PTR [rbp-0x7c0],r8d
  70f8e0:	44 89 8d 3c f8 ff ff 	mov    DWORD PTR [rbp-0x7c4],r9d
  70f8e7:	48 8b 85 50 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7b0]
  70f8ee:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  70f8f2:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  70f8f7:	0f 84 72 12 00 00    	je     710b6f
  70f8fd:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70f901:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  70f908:	8b 85 40 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x7c0]
  70f90e:	b9 00 00 00 00       	mov    ecx,0x0
  70f913:	89 c2                	mov    edx,eax
  70f915:	be 27 01 00 00       	mov    esi,0x127
  70f91a:	48 89 df             	mov    rdi,rbx
  70f91d:	e8 be b2 ef ff       	call   60abe0
  70f922:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70f926:	48 05 c0 01 00 00    	add    rax,0x1c0
  70f92c:	b9 00 00 00 00       	mov    ecx,0x0
  70f931:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  70f934:	be 28 01 00 00       	mov    esi,0x128
  70f939:	48 89 c7             	mov    rdi,rax
  70f93c:	e8 9f b2 ef ff       	call   60abe0
  70f941:	8b 85 3c f8 ff ff    	mov    eax,DWORD PTR [rbp-0x7c4]
  70f947:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70f94b:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  70f952:	b9 00 00 00 00       	mov    ecx,0x0
  70f957:	89 c2                	mov    edx,eax
  70f959:	be 29 01 00 00       	mov    esi,0x129
  70f95e:	48 89 df             	mov    rdi,rbx
  70f961:	e8 7a b2 ef ff       	call   60abe0
  70f966:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  70f96b:	74 0e                	je     70f97b
  70f96d:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70f971:	48 89 c7             	mov    rdi,rax
  70f974:	e8 43 4f dc ff       	call   4d48bc
  70f979:	eb 05                	jmp    70f980
  70f97b:	b8 00 00 00 00       	mov    eax,0x0
  70f980:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70f984:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  70f98b:	b9 00 00 00 00       	mov    ecx,0x0
  70f990:	89 c2                	mov    edx,eax
  70f992:	be 2a 01 00 00       	mov    esi,0x12a
  70f997:	48 89 df             	mov    rdi,rbx
  70f99a:	e8 41 b2 ef ff       	call   60abe0
  70f99f:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70f9a3:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  70f9aa:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  70f9ad:	b9 00 00 00 00       	mov    ecx,0x0
  70f9b2:	89 c2                	mov    edx,eax
  70f9b4:	be 2b 01 00 00       	mov    esi,0x12b
  70f9b9:	48 89 df             	mov    rdi,rbx
  70f9bc:	e8 1f b2 ef ff       	call   60abe0
  70f9c1:	c7 45 98 00 00 00 00 	mov    DWORD PTR [rbp-0x68],0x0
  70f9c8:	e9 44 10 00 00       	jmp    710a11
  70f9cd:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70f9d0:	48 98                	cdqe
  70f9d2:	48 c1 e0 03          	shl    rax,0x3
  70f9d6:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70f9dd:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70f9e0:	66 85 c0             	test   ax,ax
  70f9e3:	0f 8e 24 10 00 00    	jle    710a0d
  70f9e9:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70f9ec:	48 98                	cdqe
  70f9ee:	48 c1 e0 03          	shl    rax,0x3
  70f9f2:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70f9f9:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70f9fc:	66 3d 81 02          	cmp    ax,0x281
  70fa00:	0f 8f 07 10 00 00    	jg     710a0d
  70fa06:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fa09:	48 98                	cdqe
  70fa0b:	48 c1 e0 03          	shl    rax,0x3
  70fa0f:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fa16:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fa19:	0f bf d0             	movsx  edx,ax
  70fa1c:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  70fa23:	48 63 d2             	movsxd rdx,edx
  70fa26:	48 83 c2 01          	add    rdx,0x1
  70fa2a:	48 c1 e2 04          	shl    rdx,0x4
  70fa2e:	48 01 d0             	add    rax,rdx
  70fa31:	48 83 c0 08          	add    rax,0x8
  70fa35:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70fa38:	48 85 c0             	test   rax,rax
  70fa3b:	0f 84 cc 0f 00 00    	je     710a0d
  70fa41:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fa44:	48 98                	cdqe
  70fa46:	48 c1 e0 03          	shl    rax,0x3
  70fa4a:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fa51:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fa54:	66 3d 55 02          	cmp    ax,0x255
  70fa58:	0f 85 cd 01 00 00    	jne    70fc2b
  70fa5e:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  70fa63:	0f 84 c7 10 00 00    	je     710b30
  70fa69:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70fa6d:	48 89 c7             	mov    rdi,rax
  70fa70:	e8 1f 01 ef ff       	call   5ffb94
  70fa75:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  70fa79:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  70fa7e:	0f 84 73 0f 00 00    	je     7109f7
  70fa84:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  70fa88:	8b 80 64 71 08 00    	mov    eax,DWORD PTR [rax+0x87164]
  70fa8e:	83 f8 fe             	cmp    eax,0xfffffffe
  70fa91:	0f 84 63 0f 00 00    	je     7109fa
  70fa97:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70fa9b:	be 05 00 00 00       	mov    esi,0x5
  70faa0:	48 89 c7             	mov    rdi,rax
  70faa3:	e8 5e 4e dc ff       	call   4d4906
  70faa8:	85 c0                	test   eax,eax
  70faaa:	0f 94 c0             	sete   al
  70faad:	84 c0                	test   al,al
  70faaf:	0f 85 48 0f 00 00    	jne    7109fd
  70fab5:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fab9:	48 89 c7             	mov    rdi,rax
  70fabc:	e8 fb 4d dc ff       	call   4d48bc
  70fac1:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  70fac5:	89 82 6c 71 08 00    	mov    DWORD PTR [rdx+0x8716c],eax
  70facb:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  70facf:	8b 95 40 f8 ff ff    	mov    edx,DWORD PTR [rbp-0x7c0]
  70fad5:	89 90 70 71 08 00    	mov    DWORD PTR [rax+0x87170],edx
  70fadb:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  70fadf:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  70fae2:	89 90 74 71 08 00    	mov    DWORD PTR [rax+0x87174],edx
  70fae8:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70faeb:	48 98                	cdqe
  70faed:	48 c1 e0 03          	shl    rax,0x3
  70faf1:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70faf8:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fafb:	0f bf d0             	movsx  edx,ax
  70fafe:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  70fb05:	48 63 d2             	movsxd rdx,edx
  70fb08:	48 83 c2 01          	add    rdx,0x1
  70fb0c:	48 c1 e2 04          	shl    rdx,0x4
  70fb10:	48 01 d0             	add    rax,rdx
  70fb13:	48 83 c0 08          	add    rax,0x8
  70fb17:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70fb1a:	83 e0 01             	and    eax,0x1
  70fb1d:	84 c0                	test   al,al
  70fb1f:	74 7e                	je     70fb9f
  70fb21:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fb24:	48 98                	cdqe
  70fb26:	48 c1 e0 03          	shl    rax,0x3
  70fb2a:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fb31:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fb34:	0f bf d0             	movsx  edx,ax
  70fb37:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  70fb3e:	48 63 d2             	movsxd rdx,edx
  70fb41:	48 83 c2 01          	add    rdx,0x1
  70fb45:	48 c1 e2 04          	shl    rdx,0x4
  70fb49:	48 01 d0             	add    rax,rdx
  70fb4c:	48 83 c0 10          	add    rax,0x10
  70fb50:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70fb53:	48 03 85 58 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7a8]
  70fb5a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  70fb5d:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fb60:	48 98                	cdqe
  70fb62:	48 c1 e0 03          	shl    rax,0x3
  70fb66:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fb6d:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fb70:	0f bf c8             	movsx  ecx,ax
  70fb73:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  70fb7a:	48 63 c9             	movsxd rcx,ecx
  70fb7d:	48 83 c1 01          	add    rcx,0x1
  70fb81:	48 c1 e1 04          	shl    rcx,0x4
  70fb85:	48 01 c8             	add    rax,rcx
  70fb88:	48 83 c0 08          	add    rax,0x8
  70fb8c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70fb8f:	48 83 e8 01          	sub    rax,0x1
  70fb93:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  70fb97:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70fb9a:	48 89 c3             	mov    rbx,rax
  70fb9d:	eb 32                	jmp    70fbd1
  70fb9f:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fba2:	48 98                	cdqe
  70fba4:	48 c1 e0 03          	shl    rax,0x3
  70fba8:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fbaf:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fbb2:	0f bf d0             	movsx  edx,ax
  70fbb5:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  70fbbc:	48 63 d2             	movsxd rdx,edx
  70fbbf:	48 83 c2 01          	add    rdx,0x1
  70fbc3:	48 c1 e2 04          	shl    rdx,0x4
  70fbc7:	48 01 d0             	add    rax,rdx
  70fbca:	48 83 c0 08          	add    rax,0x8
  70fbce:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  70fbd1:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fbd5:	48 89 c7             	mov    rdi,rax
  70fbd8:	e8 ed a2 da ff       	call   4b9eca
  70fbdd:	89 c6                	mov    esi,eax
  70fbdf:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fbe2:	48 98                	cdqe
  70fbe4:	48 c1 e0 03          	shl    rax,0x3
  70fbe8:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fbef:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fbf2:	0f bf d0             	movsx  edx,ax
  70fbf5:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  70fbfc:	48 63 d2             	movsxd rdx,edx
  70fbff:	48 83 c2 01          	add    rdx,0x1
  70fc03:	48 c1 e2 04          	shl    rdx,0x4
  70fc07:	48 01 d0             	add    rax,rdx
  70fc0a:	48 83 c0 10          	add    rax,0x10
  70fc0e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  70fc11:	48 03 85 58 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7a8]
  70fc18:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70fc1c:	b9 00 00 00 00       	mov    ecx,0x0
  70fc21:	48 89 c7             	mov    rdi,rax
  70fc24:	ff d3                	call   rbx
  70fc26:	e9 fa 0d 00 00       	jmp    710a25
  70fc2b:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fc2e:	48 98                	cdqe
  70fc30:	48 c1 e0 03          	shl    rax,0x3
  70fc34:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fc3b:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fc3e:	66 3d a0 00          	cmp    ax,0xa0
  70fc42:	74 1d                	je     70fc61
  70fc44:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fc47:	48 98                	cdqe
  70fc49:	48 c1 e0 03          	shl    rax,0x3
  70fc4d:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fc54:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fc57:	66 3d d5 00          	cmp    ax,0xd5
  70fc5b:	0f 85 aa 01 00 00    	jne    70fe0b
  70fc61:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  70fc66:	74 2e                	je     70fc96
  70fc68:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fc6c:	48 89 c7             	mov    rdi,rax
  70fc6f:	e8 48 4c dc ff       	call   4d48bc
  70fc74:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70fc78:	89 82 50 18 00 00    	mov    DWORD PTR [rdx+0x1850],eax
  70fc7e:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fc82:	48 89 c7             	mov    rdi,rax
  70fc85:	e8 40 a2 da ff       	call   4b9eca
  70fc8a:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70fc8e:	89 82 7c 18 00 00    	mov    DWORD PTR [rdx+0x187c],eax
  70fc94:	eb 1c                	jmp    70fcb2
  70fc96:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70fc9a:	c7 80 50 18 00 00 ff 	mov    DWORD PTR [rax+0x1850],0xffffffff
  70fca1:	ff ff ff 
  70fca4:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70fca8:	c7 80 7c 18 00 00 00 	mov    DWORD PTR [rax+0x187c],0x0
  70fcaf:	00 00 00 
  70fcb2:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  70fcb7:	74 25                	je     70fcde
  70fcb9:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70fcbd:	48 89 c7             	mov    rdi,rax
  70fcc0:	e8 f7 4b dc ff       	call   4d48bc
  70fcc5:	89 c3                	mov    ebx,eax
  70fcc7:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fccb:	48 89 c7             	mov    rdi,rax
  70fcce:	e8 e9 4b dc ff       	call   4d48bc
  70fcd3:	39 c3                	cmp    ebx,eax
  70fcd5:	74 07                	je     70fcde
  70fcd7:	b8 01 00 00 00       	mov    eax,0x1
  70fcdc:	eb 05                	jmp    70fce3
  70fcde:	b8 00 00 00 00       	mov    eax,0x0
  70fce3:	84 c0                	test   al,al
  70fce5:	0f 84 7f 0a 00 00    	je     71076a
  70fceb:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70fcef:	48 05 c0 01 00 00    	add    rax,0x1c0
  70fcf5:	be c4 00 00 00       	mov    esi,0xc4
  70fcfa:	48 89 c7             	mov    rdi,rax
  70fcfd:	e8 38 4b dc ff       	call   4d483a
  70fd02:	85 c0                	test   eax,eax
  70fd04:	0f 9f c0             	setg   al
  70fd07:	84 c0                	test   al,al
  70fd09:	0f 84 5e 0a 00 00    	je     71076d
  70fd0f:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fd12:	48 98                	cdqe
  70fd14:	48 c1 e0 03          	shl    rax,0x3
  70fd18:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fd1f:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fd22:	66 89 85 50 ff ff ff 	mov    WORD PTR [rbp-0xb0],ax
  70fd29:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fd2c:	48 98                	cdqe
  70fd2e:	48 c1 e0 03          	shl    rax,0x3
  70fd32:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fd39:	8b 58 04             	mov    ebx,DWORD PTR [rax+0x4]
  70fd3c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70fd40:	48 05 c0 01 00 00    	add    rax,0x1c0
  70fd46:	be c4 00 00 00       	mov    esi,0xc4
  70fd4b:	48 89 c7             	mov    rdi,rax
  70fd4e:	e8 e7 4a dc ff       	call   4d483a
  70fd53:	89 d9                	mov    ecx,ebx
  70fd55:	0f af c8             	imul   ecx,eax
  70fd58:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  70fd5d:	89 c8                	mov    eax,ecx
  70fd5f:	f7 ea                	imul   edx
  70fd61:	c1 fa 05             	sar    edx,0x5
  70fd64:	89 c8                	mov    eax,ecx
  70fd66:	c1 f8 1f             	sar    eax,0x1f
  70fd69:	89 d1                	mov    ecx,edx
  70fd6b:	29 c1                	sub    ecx,eax
  70fd6d:	89 c8                	mov    eax,ecx
  70fd6f:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  70fd75:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fd79:	48 89 c7             	mov    rdi,rax
  70fd7c:	e8 3b 4b dc ff       	call   4d48bc
  70fd81:	89 c3                	mov    ebx,eax
  70fd83:	48 8b 05 3e e7 77 01 	mov    rax,QWORD PTR [rip+0x177e73e]        # 1e8e4c8
  70fd8a:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  70fd8d:	8b 95 3c f8 ff ff    	mov    edx,DWORD PTR [rbp-0x7c4]
  70fd93:	89 d1                	mov    ecx,edx
  70fd95:	29 c1                	sub    ecx,eax
  70fd97:	89 c8                	mov    eax,ecx
  70fd99:	41 89 c5             	mov    r13d,eax
  70fd9c:	44 8b a5 40 f8 ff ff 	mov    r12d,DWORD PTR [rbp-0x7c0]
  70fda3:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fda7:	48 89 c7             	mov    rdi,rax
  70fdaa:	e8 0d 4b dc ff       	call   4d48bc
  70fdaf:	89 c6                	mov    esi,eax
  70fdb1:	48 8d 95 50 ff ff ff 	lea    rdx,[rbp-0xb0]
  70fdb8:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  70fdbf:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  70fdc6:	00 
  70fdc7:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  70fdce:	00 
  70fdcf:	89 5c 24 20          	mov    DWORD PTR [rsp+0x20],ebx
  70fdd3:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  70fdda:	00 
  70fddb:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  70fde2:	00 
  70fde3:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  70fdea:	00 
  70fdeb:	44 89 2c 24          	mov    DWORD PTR [rsp],r13d
  70fdef:	41 b9 01 00 00 00    	mov    r9d,0x1
  70fdf5:	49 89 d0             	mov    r8,rdx
  70fdf8:	8b 4d 10             	mov    ecx,DWORD PTR [rbp+0x10]
  70fdfb:	44 89 e2             	mov    edx,r12d
  70fdfe:	48 89 c7             	mov    rdi,rax
  70fe01:	e8 9e f5 ff ff       	call   70f3a4
  70fe06:	e9 63 09 00 00       	jmp    71076e
  70fe0b:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fe0e:	48 98                	cdqe
  70fe10:	48 c1 e0 03          	shl    rax,0x3
  70fe14:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fe1b:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fe1e:	66 3d 0c 01          	cmp    ax,0x10c
  70fe22:	75 3c                	jne    70fe60
  70fe24:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  70fe29:	0f 84 d1 0b 00 00    	je     710a00
  70fe2f:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fe33:	48 89 c7             	mov    rdi,rax
  70fe36:	e8 a1 a0 da ff       	call   4b9edc
  70fe3b:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70fe3f:	89 82 64 18 00 00    	mov    DWORD PTR [rdx+0x1864],eax
  70fe45:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fe49:	48 89 c7             	mov    rdi,rax
  70fe4c:	e8 79 a0 da ff       	call   4b9eca
  70fe51:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70fe55:	89 82 90 18 00 00    	mov    DWORD PTR [rdx+0x1890],eax
  70fe5b:	e9 0e 09 00 00       	jmp    71076e
  70fe60:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70fe63:	48 98                	cdqe
  70fe65:	48 c1 e0 03          	shl    rax,0x3
  70fe69:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fe70:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fe73:	66 3d 60 01          	cmp    ax,0x160
  70fe77:	75 3c                	jne    70feb5
  70fe79:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  70fe7e:	0f 84 7f 0b 00 00    	je     710a03
  70fe84:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fe88:	48 89 c7             	mov    rdi,rax
  70fe8b:	e8 4c a0 da ff       	call   4b9edc
  70fe90:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70fe94:	89 82 68 18 00 00    	mov    DWORD PTR [rdx+0x1868],eax
  70fe9a:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fe9e:	48 89 c7             	mov    rdi,rax
  70fea1:	e8 24 a0 da ff       	call   4b9eca
  70fea6:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70feaa:	89 82 94 18 00 00    	mov    DWORD PTR [rdx+0x1894],eax
  70feb0:	e9 b9 08 00 00       	jmp    71076e
  70feb5:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70feb8:	48 98                	cdqe
  70feba:	48 c1 e0 03          	shl    rax,0x3
  70febe:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70fec5:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70fec8:	66 3d 25 01          	cmp    ax,0x125
  70fecc:	75 3c                	jne    70ff0a
  70fece:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  70fed3:	0f 84 2d 0b 00 00    	je     710a06
  70fed9:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fedd:	48 89 c7             	mov    rdi,rax
  70fee0:	e8 e5 9f da ff       	call   4b9eca
  70fee5:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70fee9:	89 82 fc 0e 00 00    	mov    DWORD PTR [rdx+0xefc],eax
  70feef:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70fef3:	48 89 c7             	mov    rdi,rax
  70fef6:	e8 e1 9f da ff       	call   4b9edc
  70fefb:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70feff:	89 82 00 0f 00 00    	mov    DWORD PTR [rdx+0xf00],eax
  70ff05:	e9 64 08 00 00       	jmp    71076e
  70ff0a:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70ff0d:	48 98                	cdqe
  70ff0f:	48 c1 e0 03          	shl    rax,0x3
  70ff13:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70ff1a:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70ff1d:	66 3d 72 02          	cmp    ax,0x272
  70ff21:	0f 84 80 00 00 00    	je     70ffa7
  70ff27:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70ff2a:	48 98                	cdqe
  70ff2c:	48 c1 e0 03          	shl    rax,0x3
  70ff30:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70ff37:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70ff3a:	66 3d 73 02          	cmp    ax,0x273
  70ff3e:	74 67                	je     70ffa7
  70ff40:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70ff43:	48 98                	cdqe
  70ff45:	48 c1 e0 03          	shl    rax,0x3
  70ff49:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70ff50:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70ff53:	66 3d 57 02          	cmp    ax,0x257
  70ff57:	74 4e                	je     70ffa7
  70ff59:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70ff5c:	48 98                	cdqe
  70ff5e:	48 c1 e0 03          	shl    rax,0x3
  70ff62:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70ff69:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70ff6c:	66 3d 49 02          	cmp    ax,0x249
  70ff70:	74 35                	je     70ffa7
  70ff72:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70ff75:	48 98                	cdqe
  70ff77:	48 c1 e0 03          	shl    rax,0x3
  70ff7b:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70ff82:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70ff85:	66 3d 43 02          	cmp    ax,0x243
  70ff89:	75 23                	jne    70ffae
  70ff8b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70ff8f:	48 05 c0 01 00 00    	add    rax,0x1c0
  70ff95:	be 9b 00 00 00       	mov    esi,0x9b
  70ff9a:	48 89 c7             	mov    rdi,rax
  70ff9d:	e8 98 48 dc ff       	call   4d483a
  70ffa2:	83 f8 06             	cmp    eax,0x6
  70ffa5:	75 07                	jne    70ffae
  70ffa7:	b8 01 00 00 00       	mov    eax,0x1
  70ffac:	eb 05                	jmp    70ffb3
  70ffae:	b8 00 00 00 00       	mov    eax,0x0
  70ffb3:	84 c0                	test   al,al
  70ffb5:	74 59                	je     710010
  70ffb7:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  70ffbc:	74 31                	je     70ffef
  70ffbe:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70ffc2:	48 89 c7             	mov    rdi,rax
  70ffc5:	e8 f2 48 dc ff       	call   4d48bc
  70ffca:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70ffce:	89 82 4c 18 00 00    	mov    DWORD PTR [rdx+0x184c],eax
  70ffd4:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70ffd8:	48 89 c7             	mov    rdi,rax
  70ffdb:	e8 ea 9e da ff       	call   4b9eca
  70ffe0:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70ffe4:	89 82 78 18 00 00    	mov    DWORD PTR [rdx+0x1878],eax
  70ffea:	e9 7f 07 00 00       	jmp    71076e
  70ffef:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70fff3:	c7 80 4c 18 00 00 ff 	mov    DWORD PTR [rax+0x184c],0xffffffff
  70fffa:	ff ff ff 
  70fffd:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710001:	c7 80 78 18 00 00 00 	mov    DWORD PTR [rax+0x1878],0x0
  710008:	00 00 00 
  71000b:	e9 5e 07 00 00       	jmp    71076e
  710010:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710013:	48 98                	cdqe
  710015:	48 c1 e0 03          	shl    rax,0x3
  710019:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710020:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710023:	66 83 f8 0b          	cmp    ax,0xb
  710027:	74 64                	je     71008d
  710029:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  71002c:	48 98                	cdqe
  71002e:	48 c1 e0 03          	shl    rax,0x3
  710032:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710039:	0f b7 00             	movzx  eax,WORD PTR [rax]
  71003c:	66 3d 04 01          	cmp    ax,0x104
  710040:	74 4b                	je     71008d
  710042:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710045:	48 98                	cdqe
  710047:	48 c1 e0 03          	shl    rax,0x3
  71004b:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710052:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710055:	66 3d e0 00          	cmp    ax,0xe0
  710059:	74 32                	je     71008d
  71005b:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  71005e:	48 98                	cdqe
  710060:	48 c1 e0 03          	shl    rax,0x3
  710064:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  71006b:	0f b7 00             	movzx  eax,WORD PTR [rax]
  71006e:	66 3d 6f 01          	cmp    ax,0x16f
  710072:	74 19                	je     71008d
  710074:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710077:	48 98                	cdqe
  710079:	48 c1 e0 03          	shl    rax,0x3
  71007d:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710084:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710087:	66 3d 76 01          	cmp    ax,0x176
  71008b:	75 59                	jne    7100e6
  71008d:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  710092:	74 31                	je     7100c5
  710094:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  710098:	48 89 c7             	mov    rdi,rax
  71009b:	e8 1c 48 dc ff       	call   4d48bc
  7100a0:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  7100a4:	89 82 5c 18 00 00    	mov    DWORD PTR [rdx+0x185c],eax
  7100aa:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  7100ae:	48 89 c7             	mov    rdi,rax
  7100b1:	e8 14 9e da ff       	call   4b9eca
  7100b6:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  7100ba:	89 82 88 18 00 00    	mov    DWORD PTR [rdx+0x1888],eax
  7100c0:	e9 a9 06 00 00       	jmp    71076e
  7100c5:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  7100c9:	c7 80 5c 18 00 00 ff 	mov    DWORD PTR [rax+0x185c],0xffffffff
  7100d0:	ff ff ff 
  7100d3:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  7100d7:	c7 80 88 18 00 00 00 	mov    DWORD PTR [rax+0x1888],0x0
  7100de:	00 00 00 
  7100e1:	e9 88 06 00 00       	jmp    71076e
  7100e6:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7100e9:	48 98                	cdqe
  7100eb:	48 c1 e0 03          	shl    rax,0x3
  7100ef:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  7100f6:	0f b7 00             	movzx  eax,WORD PTR [rax]
  7100f9:	66 3d dd 00          	cmp    ax,0xdd
  7100fd:	74 19                	je     710118
  7100ff:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710102:	48 98                	cdqe
  710104:	48 c1 e0 03          	shl    rax,0x3
  710108:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  71010f:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710112:	66 3d 53 01          	cmp    ax,0x153
  710116:	75 59                	jne    710171
  710118:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  71011d:	74 31                	je     710150
  71011f:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  710123:	48 89 c7             	mov    rdi,rax
  710126:	e8 91 47 dc ff       	call   4d48bc
  71012b:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  71012f:	89 82 60 18 00 00    	mov    DWORD PTR [rdx+0x1860],eax
  710135:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  710139:	48 89 c7             	mov    rdi,rax
  71013c:	e8 89 9d da ff       	call   4b9eca
  710141:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  710145:	89 82 8c 18 00 00    	mov    DWORD PTR [rdx+0x188c],eax
  71014b:	e9 1e 06 00 00       	jmp    71076e
  710150:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710154:	c7 80 60 18 00 00 ff 	mov    DWORD PTR [rax+0x1860],0xffffffff
  71015b:	ff ff ff 
  71015e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710162:	c7 80 8c 18 00 00 00 	mov    DWORD PTR [rax+0x188c],0x0
  710169:	00 00 00 
  71016c:	e9 fd 05 00 00       	jmp    71076e
  710171:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710174:	48 98                	cdqe
  710176:	48 c1 e0 03          	shl    rax,0x3
  71017a:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710181:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710184:	66 3d 51 01          	cmp    ax,0x151
  710188:	75 59                	jne    7101e3
  71018a:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  71018f:	74 31                	je     7101c2
  710191:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  710195:	48 89 c7             	mov    rdi,rax
  710198:	e8 1f 47 dc ff       	call   4d48bc
  71019d:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  7101a1:	89 82 58 18 00 00    	mov    DWORD PTR [rdx+0x1858],eax
  7101a7:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  7101ab:	48 89 c7             	mov    rdi,rax
  7101ae:	e8 17 9d da ff       	call   4b9eca
  7101b3:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  7101b7:	89 82 84 18 00 00    	mov    DWORD PTR [rdx+0x1884],eax
  7101bd:	e9 ac 05 00 00       	jmp    71076e
  7101c2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  7101c6:	c7 80 58 18 00 00 ff 	mov    DWORD PTR [rax+0x1858],0xffffffff
  7101cd:	ff ff ff 
  7101d0:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  7101d4:	c7 80 84 18 00 00 00 	mov    DWORD PTR [rax+0x1884],0x0
  7101db:	00 00 00 
  7101de:	e9 8b 05 00 00       	jmp    71076e
  7101e3:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7101e6:	48 98                	cdqe
  7101e8:	48 c1 e0 03          	shl    rax,0x3
  7101ec:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  7101f3:	0f b7 00             	movzx  eax,WORD PTR [rax]
  7101f6:	66 3d 52 01          	cmp    ax,0x152
  7101fa:	75 59                	jne    710255
  7101fc:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  710201:	74 31                	je     710234
  710203:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  710207:	48 89 c7             	mov    rdi,rax
  71020a:	e8 ad 46 dc ff       	call   4d48bc
  71020f:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  710213:	89 82 54 18 00 00    	mov    DWORD PTR [rdx+0x1854],eax
  710219:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  71021d:	48 89 c7             	mov    rdi,rax
  710220:	e8 a5 9c da ff       	call   4b9eca
  710225:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  710229:	89 82 80 18 00 00    	mov    DWORD PTR [rdx+0x1880],eax
  71022f:	e9 3a 05 00 00       	jmp    71076e
  710234:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710238:	c7 80 54 18 00 00 ff 	mov    DWORD PTR [rax+0x1854],0xffffffff
  71023f:	ff ff ff 
  710242:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710246:	c7 80 80 18 00 00 00 	mov    DWORD PTR [rax+0x1880],0x0
  71024d:	00 00 00 
  710250:	e9 19 05 00 00       	jmp    71076e
  710255:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710258:	48 98                	cdqe
  71025a:	48 c1 e0 03          	shl    rax,0x3
  71025e:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710265:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710268:	66 3d b6 01          	cmp    ax,0x1b6
  71026c:	75 59                	jne    7102c7
  71026e:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  710273:	74 31                	je     7102a6
  710275:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  710279:	48 89 c7             	mov    rdi,rax
  71027c:	e8 3b 46 dc ff       	call   4d48bc
  710281:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  710285:	89 82 6c 18 00 00    	mov    DWORD PTR [rdx+0x186c],eax
  71028b:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  71028f:	48 89 c7             	mov    rdi,rax
  710292:	e8 33 9c da ff       	call   4b9eca
  710297:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  71029b:	89 82 98 18 00 00    	mov    DWORD PTR [rdx+0x1898],eax
  7102a1:	e9 c8 04 00 00       	jmp    71076e
  7102a6:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  7102aa:	c7 80 6c 18 00 00 ff 	mov    DWORD PTR [rax+0x186c],0xffffffff
  7102b1:	ff ff ff 
  7102b4:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  7102b8:	c7 80 98 18 00 00 00 	mov    DWORD PTR [rax+0x1898],0x0
  7102bf:	00 00 00 
  7102c2:	e9 a7 04 00 00       	jmp    71076e
  7102c7:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7102ca:	48 98                	cdqe
  7102cc:	48 c1 e0 03          	shl    rax,0x3
  7102d0:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  7102d7:	0f b7 00             	movzx  eax,WORD PTR [rax]
  7102da:	66 3d c1 01          	cmp    ax,0x1c1
  7102de:	75 59                	jne    710339
  7102e0:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  7102e5:	74 31                	je     710318
  7102e7:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  7102eb:	48 89 c7             	mov    rdi,rax
  7102ee:	e8 c9 45 dc ff       	call   4d48bc
  7102f3:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  7102f7:	89 82 70 18 00 00    	mov    DWORD PTR [rdx+0x1870],eax
  7102fd:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  710301:	48 89 c7             	mov    rdi,rax
  710304:	e8 c1 9b da ff       	call   4b9eca
  710309:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  71030d:	89 82 9c 18 00 00    	mov    DWORD PTR [rdx+0x189c],eax
  710313:	e9 56 04 00 00       	jmp    71076e
  710318:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  71031c:	c7 80 70 18 00 00 ff 	mov    DWORD PTR [rax+0x1870],0xffffffff
  710323:	ff ff ff 
  710326:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  71032a:	c7 80 9c 18 00 00 00 	mov    DWORD PTR [rax+0x189c],0x0
  710331:	00 00 00 
  710334:	e9 35 04 00 00       	jmp    71076e
  710339:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  71033c:	48 98                	cdqe
  71033e:	48 c1 e0 03          	shl    rax,0x3
  710342:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710349:	0f b7 00             	movzx  eax,WORD PTR [rax]
  71034c:	66 3d 5f 02          	cmp    ax,0x25f
  710350:	0f 85 81 01 00 00    	jne    7104d7
  710356:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  71035a:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  710360:	85 c0                	test   eax,eax
  710362:	74 1e                	je     710382
  710364:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710368:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  71036e:	83 f8 01             	cmp    eax,0x1
  710371:	74 0f                	je     710382
  710373:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710377:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  71037d:	83 f8 02             	cmp    eax,0x2
  710380:	75 46                	jne    7103c8
  710382:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710386:	be 05 00 00 00       	mov    esi,0x5
  71038b:	48 89 c7             	mov    rdi,rax
  71038e:	e8 73 45 dc ff       	call   4d4906
  710393:	85 c0                	test   eax,eax
  710395:	75 15                	jne    7103ac
  710397:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  71039b:	be 06 00 00 00       	mov    esi,0x6
  7103a0:	48 89 c7             	mov    rdi,rax
  7103a3:	e8 5e 45 dc ff       	call   4d4906
  7103a8:	85 c0                	test   eax,eax
  7103aa:	74 1c                	je     7103c8
  7103ac:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  7103b0:	8b 80 58 13 00 00    	mov    eax,DWORD PTR [rax+0x1358]
  7103b6:	85 c0                	test   eax,eax
  7103b8:	7f 0e                	jg     7103c8
  7103ba:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  7103be:	8b 80 5c 13 00 00    	mov    eax,DWORD PTR [rax+0x135c]
  7103c4:	85 c0                	test   eax,eax
  7103c6:	7e 07                	jle    7103cf
  7103c8:	b8 01 00 00 00       	mov    eax,0x1
  7103cd:	eb 05                	jmp    7103d4
  7103cf:	b8 00 00 00 00       	mov    eax,0x0
  7103d4:	84 c0                	test   al,al
  7103d6:	0f 85 57 07 00 00    	jne    710b33
  7103dc:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  7103e1:	0f 84 4f 07 00 00    	je     710b36
  7103e7:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  7103eb:	48 89 c7             	mov    rdi,rax
  7103ee:	e8 a1 f7 ee ff       	call   5ffb94
  7103f3:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  7103f7:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  7103fc:	0f 84 37 07 00 00    	je     710b39
  710402:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710405:	48 98                	cdqe
  710407:	48 c1 e0 03          	shl    rax,0x3
  71040b:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710412:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  710415:	85 c0                	test   eax,eax
  710417:	7e 61                	jle    71047a
  710419:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  71041c:	0f be d8             	movsx  ebx,al
  71041f:	8b 85 40 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x7c0]
  710425:	0f b7 c8             	movzx  ecx,ax
  710428:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  71042b:	48 98                	cdqe
  71042d:	48 c1 e0 03          	shl    rax,0x3
  710431:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710438:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  71043b:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  71043f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  710446:	00 
  710447:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  71044e:	41 b9 00 00 00 00    	mov    r9d,0x0
  710454:	41 89 d8             	mov    r8d,ebx
  710457:	89 c6                	mov    esi,eax
  710459:	48 8b 05 c0 d4 77 01 	mov    rax,QWORD PTR [rip+0x177d4c0]        # 1e8d920
  710460:	48 89 c7             	mov    rdi,rax
  710463:	e8 18 d1 23 00       	call   94d580
  710468:	85 c0                	test   eax,eax
  71046a:	0f 94 c0             	sete   al
  71046d:	84 c0                	test   al,al
  71046f:	0f 84 f9 02 00 00    	je     71076e
  710475:	e9 c0 06 00 00       	jmp    710b3a
  71047a:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  71047d:	44 0f be e0          	movsx  r12d,al
  710481:	8b 85 40 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x7c0]
  710487:	0f b7 d8             	movzx  ebx,ax
  71048a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  71048e:	48 89 c7             	mov    rdi,rax
  710491:	e8 38 44 dc ff       	call   4d48ce
  710496:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  71049a:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  7104a1:	00 
  7104a2:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  7104a9:	41 b9 00 00 00 00    	mov    r9d,0x0
  7104af:	45 89 e0             	mov    r8d,r12d
  7104b2:	89 d9                	mov    ecx,ebx
  7104b4:	89 c6                	mov    esi,eax
  7104b6:	48 8b 05 63 d4 77 01 	mov    rax,QWORD PTR [rip+0x177d463]        # 1e8d920
  7104bd:	48 89 c7             	mov    rdi,rax
  7104c0:	e8 fd d1 23 00       	call   94d6c2
  7104c5:	85 c0                	test   eax,eax
  7104c7:	0f 94 c0             	sete   al
  7104ca:	84 c0                	test   al,al
  7104cc:	0f 84 9c 02 00 00    	je     71076e
  7104d2:	e9 63 06 00 00       	jmp    710b3a
  7104d7:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7104da:	48 98                	cdqe
  7104dc:	48 c1 e0 03          	shl    rax,0x3
  7104e0:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  7104e7:	0f b7 00             	movzx  eax,WORD PTR [rax]
  7104ea:	66 3d 71 02          	cmp    ax,0x271
  7104ee:	0f 85 7a 02 00 00    	jne    71076e
  7104f4:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  7104f9:	0f 84 0a 05 00 00    	je     710a09
  7104ff:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  710503:	48 89 c7             	mov    rdi,rax
  710506:	e8 89 f6 ee ff       	call   5ffb94
  71050b:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  71050f:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  710514:	0f 84 f2 04 00 00    	je     710a0c
  71051a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  71051e:	8b 80 5c 13 00 00    	mov    eax,DWORD PTR [rax+0x135c]
  710524:	85 c0                	test   eax,eax
  710526:	7f 0e                	jg     710536
  710528:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  71052c:	8b 80 58 13 00 00    	mov    eax,DWORD PTR [rax+0x1358]
  710532:	85 c0                	test   eax,eax
  710534:	7e 30                	jle    710566
  710536:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  71053a:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  710540:	48 8d 0d b2 8d cc 00 	lea    rcx,[rip+0xcc8db2]        # 13d92f9
  710547:	ba 38 00 00 00       	mov    edx,0x38
  71054c:	89 c6                	mov    esi,eax
  71054e:	48 8b 05 93 c4 77 01 	mov    rax,QWORD PTR [rip+0x177c493]        # 1e8c9e8
  710555:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  71055c:	e8 f9 dc f3 ff       	call   64e25a
  710561:	e9 a7 04 00 00       	jmp    710a0d
  710566:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710569:	48 98                	cdqe
  71056b:	48 c1 e0 03          	shl    rax,0x3
  71056f:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710576:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  710579:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  71057d:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  710584:	98                   	cwde
  710585:	39 c2                	cmp    edx,eax
  710587:	7d 30                	jge    7105b9
  710589:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  71058d:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  710593:	48 8d 0d 5f 8d cc 00 	lea    rcx,[rip+0xcc8d5f]        # 13d92f9
  71059a:	ba 36 00 00 00       	mov    edx,0x36
  71059f:	89 c6                	mov    esi,eax
  7105a1:	48 8b 05 40 c4 77 01 	mov    rax,QWORD PTR [rip+0x177c440]        # 1e8c9e8
  7105a8:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  7105af:	e8 a6 dc f3 ff       	call   64e25a
  7105b4:	e9 54 04 00 00       	jmp    710a0d
  7105b9:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  7105bd:	48 89 c7             	mov    rdi,rax
  7105c0:	e8 09 43 dc ff       	call   4d48ce
  7105c5:	89 c6                	mov    esi,eax
  7105c7:	48 8b 05 52 d3 77 01 	mov    rax,QWORD PTR [rip+0x177d352]        # 1e8d920
  7105ce:	48 89 c7             	mov    rdi,rax
  7105d1:	e8 6c 57 02 00       	call   735d42
  7105d6:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  7105d9:	83 7d b8 00          	cmp    DWORD PTR [rbp-0x48],0x0
  7105dd:	7f 30                	jg     71060f
  7105df:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  7105e3:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  7105e9:	48 8d 0d 09 8d cc 00 	lea    rcx,[rip+0xcc8d09]        # 13d92f9
  7105f0:	ba 37 00 00 00       	mov    edx,0x37
  7105f5:	89 c6                	mov    esi,eax
  7105f7:	48 8b 05 ea c3 77 01 	mov    rax,QWORD PTR [rip+0x177c3ea]        # 1e8c9e8
  7105fe:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  710605:	e8 50 dc f3 ff       	call   64e25a
  71060a:	e9 fe 03 00 00       	jmp    710a0d
  71060f:	48 8d 85 60 f8 ff ff 	lea    rax,[rbp-0x7a0]
  710616:	48 89 c7             	mov    rdi,rax
  710619:	e8 e6 a4 03 00       	call   74ab04
  71061e:	48 8d 95 60 f8 ff ff 	lea    rdx,[rbp-0x7a0]
  710625:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  710628:	49 89 d1             	mov    r9,rdx
  71062b:	41 b8 00 00 00 00    	mov    r8d,0x0
  710631:	89 c1                	mov    ecx,eax
  710633:	ba 06 00 00 00       	mov    edx,0x6
  710638:	be 01 00 00 00       	mov    esi,0x1
  71063d:	48 8b 05 84 de 77 01 	mov    rax,QWORD PTR [rip+0x177de84]        # 1e8e4c8
  710644:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  71064b:	e8 56 a8 06 00       	call   77aea6
  710650:	48 8d 85 60 f8 ff ff 	lea    rax,[rbp-0x7a0]
  710657:	ba 00 00 00 00       	mov    edx,0x0
  71065c:	48 89 c6             	mov    rsi,rax
  71065f:	48 8b 05 62 de 77 01 	mov    rax,QWORD PTR [rip+0x177de62]        # 1e8e4c8
  710666:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  71066d:	e8 86 82 06 00       	call   7788f8
  710672:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  710675:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  710679:	0f 8e da 00 00 00    	jle    710759
  71067f:	48 8b 05 42 de 77 01 	mov    rax,QWORD PTR [rip+0x177de42]        # 1e8e4c8
  710686:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  71068d:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  710690:	89 d6                	mov    esi,edx
  710692:	48 89 c7             	mov    rdi,rax
  710695:	e8 e6 37 de ff       	call   4f3e80
  71069a:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  71069e:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  7106a3:	0f 84 b0 00 00 00    	je     710759
  7106a9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  7106ad:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  7106b4:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  7106b7:	41 b9 00 00 00 00    	mov    r9d,0x0
  7106bd:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  7106c3:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  7106c8:	ba 02 00 00 00       	mov    edx,0x2
  7106cd:	89 c6                	mov    esi,eax
  7106cf:	48 89 df             	mov    rdi,rbx
  7106d2:	e8 87 26 05 00       	call   762d5e
  7106d7:	85 c0                	test   eax,eax
  7106d9:	0f 9e c0             	setle  al
  7106dc:	84 c0                	test   al,al
  7106de:	74 1f                	je     7106ff
  7106e0:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  7106e3:	ba 00 00 00 00       	mov    edx,0x0
  7106e8:	89 c6                	mov    esi,eax
  7106ea:	48 8b 05 d7 dd 77 01 	mov    rax,QWORD PTR [rip+0x177ddd7]        # 1e8e4c8
  7106f1:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  7106f8:	e8 1b 97 06 00       	call   779e18
  7106fd:	eb 5a                	jmp    710759
  7106ff:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  710703:	48 89 c7             	mov    rdi,rax
  710706:	e8 ab c9 03 00       	call   74d0b6
  71070b:	48 89 c2             	mov    rdx,rax
  71070e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  710712:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  710718:	48 89 d1             	mov    rcx,rdx
  71071b:	ba 04 00 00 00       	mov    edx,0x4
  710720:	89 c6                	mov    esi,eax
  710722:	48 8b 05 bf c2 77 01 	mov    rax,QWORD PTR [rip+0x177c2bf]        # 1e8c9e8
  710729:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  710730:	e8 25 db f3 ff       	call   64e25a
  710735:	eb 22                	jmp    710759
  710737:	89 d3                	mov    ebx,edx
  710739:	49 89 c4             	mov    r12,rax
  71073c:	48 8d 85 60 f8 ff ff 	lea    rax,[rbp-0x7a0]
  710743:	48 89 c7             	mov    rdi,rax
  710746:	e8 9b a5 03 00       	call   74ace6
  71074b:	4c 89 e0             	mov    rax,r12
  71074e:	48 63 d3             	movsxd rdx,ebx
  710751:	48 89 c7             	mov    rdi,rax
  710754:	e8 cf b0 d3 ff       	call   44b828
  710759:	48 8d 85 60 f8 ff ff 	lea    rax,[rbp-0x7a0]
  710760:	48 89 c7             	mov    rdi,rax
  710763:	e8 7e a5 03 00       	call   74ace6
  710768:	eb 04                	jmp    71076e
  71076a:	90                   	nop
  71076b:	eb 01                	jmp    71076e
  71076d:	90                   	nop
  71076e:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710771:	48 98                	cdqe
  710773:	48 c1 e0 03          	shl    rax,0x3
  710777:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  71077e:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  710781:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  710784:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710787:	48 98                	cdqe
  710789:	48 c1 e0 03          	shl    rax,0x3
  71078d:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710794:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710797:	0f bf d0             	movsx  edx,ax
  71079a:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  7107a1:	48 63 d2             	movsxd rdx,edx
  7107a4:	48 83 c2 01          	add    rdx,0x1
  7107a8:	48 c1 e2 04          	shl    rdx,0x4
  7107ac:	48 01 d0             	add    rax,rdx
  7107af:	48 83 c0 08          	add    rax,0x8
  7107b3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  7107b6:	83 e0 01             	and    eax,0x1
  7107b9:	84 c0                	test   al,al
  7107bb:	74 7b                	je     710838
  7107bd:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7107c0:	48 98                	cdqe
  7107c2:	48 c1 e0 03          	shl    rax,0x3
  7107c6:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  7107cd:	0f b7 00             	movzx  eax,WORD PTR [rax]
  7107d0:	0f bf d0             	movsx  edx,ax
  7107d3:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  7107da:	48 63 d2             	movsxd rdx,edx
  7107dd:	48 83 c2 01          	add    rdx,0x1
  7107e1:	48 c1 e2 04          	shl    rdx,0x4
  7107e5:	48 01 d0             	add    rax,rdx
  7107e8:	48 83 c0 10          	add    rax,0x10
  7107ec:	48 8b 00             	mov    rax,QWORD PTR [rax]
  7107ef:	48 03 85 58 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7a8]
  7107f6:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7107f9:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7107fc:	48 98                	cdqe
  7107fe:	48 c1 e0 03          	shl    rax,0x3
  710802:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710809:	0f b7 00             	movzx  eax,WORD PTR [rax]
  71080c:	0f bf c8             	movsx  ecx,ax
  71080f:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  710816:	48 63 c9             	movsxd rcx,ecx
  710819:	48 83 c1 01          	add    rcx,0x1
  71081d:	48 c1 e1 04          	shl    rcx,0x4
  710821:	48 01 c8             	add    rax,rcx
  710824:	48 83 c0 08          	add    rax,0x8
  710828:	48 8b 00             	mov    rax,QWORD PTR [rax]
  71082b:	48 83 e8 01          	sub    rax,0x1
  71082f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  710833:	48 8b 00             	mov    rax,QWORD PTR [rax]
  710836:	eb 32                	jmp    71086a
  710838:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  71083b:	48 98                	cdqe
  71083d:	48 c1 e0 03          	shl    rax,0x3
  710841:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710848:	0f b7 00             	movzx  eax,WORD PTR [rax]
  71084b:	0f bf d0             	movsx  edx,ax
  71084e:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  710855:	48 63 d2             	movsxd rdx,edx
  710858:	48 83 c2 01          	add    rdx,0x1
  71085c:	48 c1 e2 04          	shl    rdx,0x4
  710860:	48 01 d0             	add    rax,rdx
  710863:	48 83 c0 08          	add    rax,0x8
  710867:	48 8b 00             	mov    rax,QWORD PTR [rax]
  71086a:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  71086d:	48 63 d2             	movsxd rdx,edx
  710870:	48 c1 e2 03          	shl    rdx,0x3
  710874:	48 03 95 48 f8 ff ff 	add    rdx,QWORD PTR [rbp-0x7b8]
  71087b:	0f b7 12             	movzx  edx,WORD PTR [rdx]
  71087e:	0f bf ca             	movsx  ecx,dx
  710881:	48 8b 95 58 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x7a8]
  710888:	48 63 c9             	movsxd rcx,ecx
  71088b:	48 83 c1 01          	add    rcx,0x1
  71088f:	48 c1 e1 04          	shl    rcx,0x4
  710893:	48 01 ca             	add    rdx,rcx
  710896:	48 83 c2 10          	add    rdx,0x10
  71089a:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  71089d:	48 89 d3             	mov    rbx,rdx
  7108a0:	48 03 9d 58 f8 ff ff 	add    rbx,QWORD PTR [rbp-0x7a8]
  7108a7:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  7108ab:	8b 75 9c             	mov    esi,DWORD PTR [rbp-0x64]
  7108ae:	b9 00 00 00 00       	mov    ecx,0x0
  7108b3:	48 89 df             	mov    rdi,rbx
  7108b6:	ff d0                	call   rax
  7108b8:	83 7d 28 00          	cmp    DWORD PTR [rbp+0x28],0x0
  7108bc:	74 7b                	je     710939
  7108be:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  7108c5:	48 05 38 28 00 00    	add    rax,0x2838
  7108cb:	48 89 c7             	mov    rdi,rax
  7108ce:	e8 0d 59 02 00       	call   7361e0
  7108d3:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  7108da:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7108dd:	48 98                	cdqe
  7108df:	48 c1 e0 03          	shl    rax,0x3
  7108e3:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  7108ea:	0f b7 00             	movzx  eax,WORD PTR [rax]
  7108ed:	98                   	cwde
  7108ee:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  7108f1:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  7108f8:	48 8d 90 38 28 00 00 	lea    rdx,[rax+0x2838]
  7108ff:	48 8d 45 84          	lea    rax,[rbp-0x7c]
  710903:	48 89 c6             	mov    rsi,rax
  710906:	48 89 d7             	mov    rdi,rdx
  710909:	e8 ac 58 02 00       	call   7361ba
  71090e:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  710915:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  71091c:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  710923:	48 89 d6             	mov    rsi,rdx
  710926:	48 89 c7             	mov    rdi,rax
  710929:	e8 cc 58 02 00       	call   7361fa
  71092e:	84 c0                	test   al,al
  710930:	74 07                	je     710939
  710932:	b8 01 00 00 00       	mov    eax,0x1
  710937:	eb 05                	jmp    71093e
  710939:	b8 00 00 00 00       	mov    eax,0x0
  71093e:	84 c0                	test   al,al
  710940:	0f 84 c7 00 00 00    	je     710a0d
  710946:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710949:	48 98                	cdqe
  71094b:	48 c1 e0 03          	shl    rax,0x3
  71094f:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710956:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710959:	98                   	cwde
  71095a:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  71095d:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  710964:	48 8d 90 38 28 00 00 	lea    rdx,[rax+0x2838]
  71096b:	48 8d 45 88          	lea    rax,[rbp-0x78]
  71096f:	48 89 c6             	mov    rsi,rax
  710972:	48 89 d7             	mov    rdi,rdx
  710975:	e8 04 57 02 00       	call   73607e
  71097a:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  71097e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  710982:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  710985:	85 c0                	test   eax,eax
  710987:	0f 8e 80 00 00 00    	jle    710a0d
  71098d:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710990:	48 98                	cdqe
  710992:	48 c1 e0 03          	shl    rax,0x3
  710996:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  71099d:	0f b7 00             	movzx  eax,WORD PTR [rax]
  7109a0:	98                   	cwde
  7109a1:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  7109a4:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  7109a8:	48 8d 90 c0 0a 00 00 	lea    rdx,[rax+0xac0]
  7109af:	48 8d 45 8c          	lea    rax,[rbp-0x74]
  7109b3:	48 89 c6             	mov    rsi,rax
  7109b6:	48 89 d7             	mov    rdi,rdx
  7109b9:	e8 5e 58 02 00       	call   73621c
  7109be:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  7109c2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  7109c6:	8b 00                	mov    eax,DWORD PTR [rax]
  7109c8:	8d 50 01             	lea    edx,[rax+0x1]
  7109cb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  7109cf:	89 10                	mov    DWORD PTR [rax],edx
  7109d1:	48 8b 05 f0 da 77 01 	mov    rax,QWORD PTR [rip+0x177daf0]        # 1e8e4c8
  7109d8:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  7109db:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  7109df:	8b 50 20             	mov    edx,DWORD PTR [rax+0x20]
  7109e2:	89 d0                	mov    eax,edx
  7109e4:	c1 e0 03             	shl    eax,0x3
  7109e7:	01 d0                	add    eax,edx
  7109e9:	01 c0                	add    eax,eax
  7109eb:	8d 14 01             	lea    edx,[rcx+rax*1]
  7109ee:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  7109f2:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  7109f5:	eb 16                	jmp    710a0d
  7109f7:	90                   	nop
  7109f8:	eb 13                	jmp    710a0d
  7109fa:	90                   	nop
  7109fb:	eb 10                	jmp    710a0d
  7109fd:	90                   	nop
  7109fe:	eb 0d                	jmp    710a0d
  710a00:	90                   	nop
  710a01:	eb 0a                	jmp    710a0d
  710a03:	90                   	nop
  710a04:	eb 07                	jmp    710a0d
  710a06:	90                   	nop
  710a07:	eb 04                	jmp    710a0d
  710a09:	90                   	nop
  710a0a:	eb 01                	jmp    710a0d
  710a0c:	90                   	nop
  710a0d:	83 45 98 01          	add    DWORD PTR [rbp-0x68],0x1
  710a11:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710a14:	3b 85 44 f8 ff ff    	cmp    eax,DWORD PTR [rbp-0x7bc]
  710a1a:	0f 9c c0             	setl   al
  710a1d:	84 c0                	test   al,al
  710a1f:	0f 85 a8 ef ff ff    	jne    70f9cd
  710a25:	8b 85 40 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x7c0]
  710a2b:	89 c6                	mov    esi,eax
  710a2d:	48 8b 05 ec ce 77 01 	mov    rax,QWORD PTR [rip+0x177ceec]        # 1e8d920
  710a34:	48 89 c7             	mov    rdi,rax
  710a37:	e8 d2 69 ec ff       	call   5d740e
  710a3c:	85 c0                	test   eax,eax
  710a3e:	74 24                	je     710a64
  710a40:	8b 95 3c f8 ff ff    	mov    edx,DWORD PTR [rbp-0x7c4]
  710a46:	48 8b 05 7b da 77 01 	mov    rax,QWORD PTR [rip+0x177da7b]        # 1e8e4c8
  710a4d:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  710a50:	39 c2                	cmp    edx,eax
  710a52:	7f 09                	jg     710a5d
  710a54:	83 bd 3c f8 ff ff ff 	cmp    DWORD PTR [rbp-0x7c4],0xffffffff
  710a5b:	75 07                	jne    710a64
  710a5d:	b8 01 00 00 00       	mov    eax,0x1
  710a62:	eb 05                	jmp    710a69
  710a64:	b8 00 00 00 00       	mov    eax,0x0
  710a69:	84 c0                	test   al,al
  710a6b:	0f 84 c9 00 00 00    	je     710b3a
  710a71:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710a75:	48 89 c7             	mov    rdi,rax
  710a78:	e8 17 f1 ee ff       	call   5ffb94
  710a7d:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  710a81:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  710a86:	74 6c                	je     710af4
  710a88:	83 bd 3c f8 ff ff ff 	cmp    DWORD PTR [rbp-0x7c4],0xffffffff
  710a8f:	75 28                	jne    710ab9
  710a91:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  710a95:	8b 9d 40 f8 ff ff    	mov    ebx,DWORD PTR [rbp-0x7c0]
  710a9b:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  710aa2:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  710aa8:	b9 01 00 00 00       	mov    ecx,0x1
  710aad:	89 de                	mov    esi,ebx
  710aaf:	48 89 c7             	mov    rdi,rax
  710ab2:	e8 e9 ec ff ff       	call   70f7a0
  710ab7:	eb 3b                	jmp    710af4
  710ab9:	48 8b 05 08 da 77 01 	mov    rax,QWORD PTR [rip+0x177da08]        # 1e8e4c8
  710ac0:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  710ac3:	8b 95 3c f8 ff ff    	mov    edx,DWORD PTR [rbp-0x7c4]
  710ac9:	89 d1                	mov    ecx,edx
  710acb:	29 c1                	sub    ecx,eax
  710acd:	89 c8                	mov    eax,ecx
  710acf:	89 c1                	mov    ecx,eax
  710ad1:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  710ad5:	8b 9d 40 f8 ff ff    	mov    ebx,DWORD PTR [rbp-0x7c0]
  710adb:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  710ae2:	41 89 c8             	mov    r8d,ecx
  710ae5:	b9 01 00 00 00       	mov    ecx,0x1
  710aea:	89 de                	mov    esi,ebx
  710aec:	48 89 c7             	mov    rdi,rax
  710aef:	e8 ac ec ff ff       	call   70f7a0
  710af4:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  710af7:	c1 e0 10             	shl    eax,0x10
  710afa:	03 85 40 f8 ff ff    	add    eax,DWORD PTR [rbp-0x7c0]
  710b00:	48 98                	cdqe
  710b02:	48 89 c2             	mov    rdx,rax
  710b05:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710b09:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  710b10:	41 b9 01 00 00 00    	mov    r9d,0x1
  710b16:	41 b8 00 00 00 00    	mov    r8d,0x0
  710b1c:	b9 01 00 00 00       	mov    ecx,0x1
  710b21:	be 0b 00 00 00       	mov    esi,0xb
  710b26:	48 89 c7             	mov    rdi,rax
  710b29:	e8 82 a6 e9 ff       	call   5ab1b0
  710b2e:	eb 0a                	jmp    710b3a
  710b30:	90                   	nop
  710b31:	eb 07                	jmp    710b3a
  710b33:	90                   	nop
  710b34:	eb 04                	jmp    710b3a
  710b36:	90                   	nop
  710b37:	eb 01                	jmp    710b3a
  710b39:	90                   	nop
  710b3a:	48 8b 05 87 d9 77 01 	mov    rax,QWORD PTR [rip+0x177d987]        # 1e8e4c8
  710b41:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  710b44:	3b 85 3c f8 ff ff    	cmp    eax,DWORD PTR [rbp-0x7c4]
  710b4a:	73 26                	jae    710b72
  710b4c:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  710b50:	8b 85 40 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x7c0]
  710b56:	48 89 d1             	mov    rcx,rdx
  710b59:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  710b5c:	89 c6                	mov    esi,eax
  710b5e:	48 8b 05 bb cd 77 01 	mov    rax,QWORD PTR [rip+0x177cdbb]        # 1e8d920
  710b65:	48 89 c7             	mov    rdi,rax
  710b68:	e8 1d 1c fb ff       	call   6c278a
  710b6d:	eb 04                	jmp    710b73
  710b6f:	90                   	nop
  710b70:	eb 01                	jmp    710b73
  710b72:	90                   	nop
  710b73:	48 81 c4 f8 07 00 00 	add    rsp,0x7f8
  710b7a:	5b                   	pop    rbx
  710b7b:	41 5c                	pop    r12
  710b7d:	41 5d                	pop    r13
  710b7f:	c9                   	leave
  710b80:	c3                   	ret
